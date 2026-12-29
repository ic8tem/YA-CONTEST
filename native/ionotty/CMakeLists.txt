# yartty — the RTTY engine of YA-CONTEST as ONE shared library:
#   yartty.dll (Windows), libyartty.so (Linux), libyartty.dylib (macOS)
# = IonoTTY core (OK2ZAW) + DeepRTTY (decoder C) + miniaudio + yartty.c API.
#
# Linux:   cmake -S . -B build -DCMAKE_BUILD_TYPE=Release && cmake --build build
# Windows (cross, from Linux): see build.sh (mingw-w64 toolchain files in cmake/)
# macOS:   cmake -S . -B build -DCMAKE_BUILD_TYPE=Release \
#                -DCMAKE_OSX_ARCHITECTURES="arm64;x86_64" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
#          (universal: AVX2 kernels only in the x86_64 slice)
#
# GPL-3.0-or-later.
cmake_minimum_required(VERSION 3.16)
project(yartty C)
set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
if(NOT CMAKE_BUILD_TYPE AND NOT CMAKE_CONFIGURATION_TYPES)
  set(CMAKE_BUILD_TYPE Release)
endif()
if(MSVC)
  message(FATAL_ERROR "yartty needs GCC or Clang (decoder C embeds its weights with .incbin); "
                      "on Windows use MinGW-w64 (see build.sh)")
endif()

option(YARTTY_DEEP "build decoder C (DeepRTTY)" ON)
option(YARTTY_TESTS "build test_yartty" ON)

set(V ${CMAKE_CURRENT_SOURCE_DIR}/vendor)
set(DR ${V}/third_party/drtty)

# x86 by what the compiler targets (as IonoTTY: a MinGW toolchain file
# often leaves CMAKE_SYSTEM_PROCESSOR empty)
include(CheckCSourceCompiles)
check_c_source_compiles("#if !defined(__x86_64__) && !defined(__i386__)
#error not x86
#endif
int main(void) { return 0; }" YARTTY_X86)
check_c_source_compiles("#if !defined(__i386__)
#error not i386
#endif
int main(void) { return 0; }" YARTTY_I386)

set(CORE_SRC
  ${V}/core/rtty_dec.c ${V}/core/front.c ${V}/core/spectrum.c ${V}/core/words.c
  ${V}/core/deeplex.c ${V}/core/cty.c ${V}/core/tx.c)

set(YARTTY_SRC yartty.c ${CORE_SRC})
if(YARTTY_DEEP)
  list(APPEND YARTTY_SRC
    ${DR}/drtty_front.c ${DR}/drtty_kernel.c ${DR}/drtty_merge.c
    ${DR}/drtty_enc_generic.c ${DR}/drtty_enc_sse.c ${DR}/drtty_enc_avx2.c ${DR}/glue.c
    ${V}/core/deep.c)
endif()

add_library(yartty SHARED ${YARTTY_SRC})
target_include_directories(yartty PRIVATE ${CMAKE_CURRENT_SOURCE_DIR} ${V}/core)
target_compile_definitions(yartty PRIVATE YARTTY_BUILD=1)
set_target_properties(yartty PROPERTIES C_VISIBILITY_PRESET hidden PREFIX "lib")
if(WIN32)
  set_target_properties(yartty PROPERTIES PREFIX "")   # yartty.dll
endif()
target_compile_options(yartty PRIVATE -O2 -Wall -Wno-unused-function)

if(YARTTY_DEEP)
  target_compile_definitions(yartty PRIVATE YARTTY_DEEP=1)
  # the DeepRTTY files: their GLib shim first, and IonoTTY's flags
  set(DEEP_FILES ${DR}/drtty_front.c ${DR}/drtty_kernel.c ${DR}/drtty_merge.c
      ${DR}/drtty_enc_generic.c ${DR}/drtty_enc_sse.c ${DR}/drtty_enc_avx2.c ${DR}/glue.c
      ${V}/core/deep.c)
  set_source_files_properties(${DEEP_FILES} PROPERTIES
    INCLUDE_DIRECTORIES "${DR}/compat;${DR};${V}/core"
    COMPILE_OPTIONS "-ffp-contract=off")
  # yartty.c reads the ISA name from drtty_kernel.h (needs the shim too)
  set_source_files_properties(yartty.c PROPERTIES INCLUDE_DIRECTORIES "${DR}/compat;${DR}")
  # the weights go in with .incbin (5 MB)
  set_source_files_properties(${DR}/glue.c PROPERTIES
    COMPILE_DEFINITIONS "DRTTY_BLOB_PATH=${DR}/deeprtty.bin"
    OBJECT_DEPENDS ${DR}/deeprtty.bin)

  # Per-ISA encoders; glue.c picks at run time (__builtin_cpu_supports):
  # AVX2+FMA if the CPU has it, else SSE2, else the generic encoder.
  if(APPLE AND CMAKE_OSX_ARCHITECTURES MATCHES "x86_64" AND CMAKE_OSX_ARCHITECTURES MATCHES "arm64")
    # COMPILE_FLAGS (stringa) perché il prefisso SHELL: non vale per le proprietà dei sorgenti con make
    set_property(SOURCE ${DR}/drtty_enc_avx2.c APPEND_STRING PROPERTY COMPILE_FLAGS
      " -Xarch_x86_64 -mavx2 -Xarch_x86_64 -mfma")
  elseif(YARTTY_X86)
    set_property(SOURCE ${DR}/drtty_enc_avx2.c APPEND PROPERTY COMPILE_OPTIONS -mavx2 -mfma)
    # 32-bit x86 has no SSE2 by default: build the SSE encoder with it (it
    # only runs when picked; every CPU that runs Windows 7 x86 well has SSE2)
    if(YARTTY_I386)
      set_property(SOURCE ${DR}/drtty_enc_sse.c APPEND PROPERTY COMPILE_OPTIONS -msse2)
    endif()
  endif()
endif()

if(YARTTY_I386)
  # 32-bit: the caller (e.g. .NET's x86 JIT, MSVC code) may enter with a
  # 4-byte aligned stack; realign where SSE locals need 16
  target_compile_options(yartty PRIVATE -mstackrealign -mfpmath=sse -msse2)
endif()

if(WIN32)
  # Windows 7 and later; the DLL depends only on system DLLs (KERNEL32,
  # msvcrt, ole32 loaded by miniaudio at run time …)
  target_compile_definitions(yartty PRIVATE _WIN32_WINNT=0x0601 WINVER=0x0601 _USE_MATH_DEFINES)
  if(MINGW)
    # GCC on Windows does not keep the stack 32-byte aligned for AVX spills
    # (GCC bug 54412): let the assembler turn aligned vector moves into
    # unaligned ones (same speed on AVX2 CPUs, no crash)
    target_compile_options(yartty PRIVATE "-Wa,-muse-unaligned-vector-move")
    target_link_options(yartty PRIVATE -static -static-libgcc -Wl,--no-insert-timestamp)
    target_link_libraries(yartty PRIVATE winmm ole32)
  endif()
elseif(APPLE)
  target_link_libraries(yartty PRIVATE m "-framework CoreFoundation" "-framework CoreAudio"
                        "-framework AudioToolbox" "-framework AudioUnit")
else()
  find_package(Threads REQUIRED)
  target_link_libraries(yartty PRIVATE m Threads::Threads ${CMAKE_DL_LIBS})
  target_link_options(yartty PRIVATE -Wl,--no-undefined)
  # a library built on a new distro that loads on old ones (glibc >= 2.17)
  option(YARTTY_GLIBC_COMPAT "bind old glibc symbol versions (Linux x86-64)" ON)
  if(YARTTY_GLIBC_COMPAT AND YARTTY_X86 AND CMAKE_SIZEOF_VOID_P EQUAL 8)
    target_compile_options(yartty PRIVATE -include ${CMAKE_CURRENT_SOURCE_DIR}/compat/glibc_compat.h)
    # before glibc 2.34 pthread_* and dl* lived in libpthread / libdl
    target_link_options(yartty PRIVATE -Wl,--no-as-needed -l:libpthread.so.0 -l:libdl.so.2 -Wl,--as-needed)
  endif()
endif()

if(YARTTY_TESTS)
  add_executable(test_yartty test_yartty.c)
  target_link_libraries(test_yartty PRIVATE yartty)
  if(NOT WIN32)
    target_link_libraries(test_yartty PRIVATE m)
  endif()
endif()

install(TARGETS yartty RUNTIME DESTINATION . LIBRARY DESTINATION . ARCHIVE DESTINATION lib)
