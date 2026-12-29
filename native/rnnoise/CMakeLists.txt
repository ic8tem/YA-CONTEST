# yadenoise — neural noise reduction (RNNoise 0.1.1, BSD-3-Clause) for listening
# to SSB/AM/FM on the PC, with miniaudio (shared with native/ionotty) for the
# monitor path. One shared library:
#   yadenoise.dll (Windows), libyadenoise.so (Linux), libyadenoise.dylib (macOS)
# Build: ./build.sh [linux|win64|win32|mac|all] [--test]   (same toolchains as native/ionotty)
# GPL-3.0-or-later (RNNoise files: BSD-3-Clause, vendor/COPYING).
cmake_minimum_required(VERSION 3.16)
project(yadenoise C)
set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
if(NOT CMAKE_BUILD_TYPE AND NOT CMAKE_CONFIGURATION_TYPES)
  set(CMAKE_BUILD_TYPE Release)
endif()
option(YADN_TESTS "build test_yadenoise" ON)

set(V ${CMAKE_CURRENT_SOURCE_DIR}/vendor)
include(CheckCSourceCompiles)
check_c_source_compiles("#if !defined(__i386__) && !defined(_M_IX86)
#error not i386
#endif
int main(void) { return 0; }" YADN_I386)

add_library(yadenoise SHARED yadenoise.c
  ${V}/src/denoise.c ${V}/src/rnn.c ${V}/src/rnn_data.c ${V}/src/pitch.c
  ${V}/src/kiss_fft.c ${V}/src/celt_lpc.c)
target_include_directories(yadenoise PRIVATE ${CMAKE_CURRENT_SOURCE_DIR} ${V}/include ${V}/src)
# RNNOISE_EXPORT empty: the rnnoise_* symbols stay inside (hidden), only yadn_* are exported
target_compile_definitions(yadenoise PRIVATE YADN_BUILD=1 RNNOISE_EXPORT=)
set_target_properties(yadenoise PROPERTIES C_VISIBILITY_PRESET hidden PREFIX "lib")
if(WIN32)
  set_target_properties(yadenoise PROPERTIES PREFIX "")
endif()
if(NOT MSVC)
  target_compile_options(yadenoise PRIVATE -O2 -Wall -Wno-unused-function -Wno-unused-variable -Wno-unused-but-set-variable)
endif()
if(YADN_I386 AND NOT MSVC)
  # 32-bit caller may enter with a 4-byte aligned stack
  target_compile_options(yadenoise PRIVATE -mstackrealign -mfpmath=sse -msse2)
endif()

if(WIN32)
  target_compile_definitions(yadenoise PRIVATE _WIN32_WINNT=0x0601 WINVER=0x0601 _USE_MATH_DEFINES)
  if(MINGW)
    target_link_options(yadenoise PRIVATE -static -static-libgcc -Wl,--no-insert-timestamp)
    target_link_libraries(yadenoise PRIVATE winmm ole32)
  endif()
elseif(APPLE)
  target_link_libraries(yadenoise PRIVATE m "-framework CoreFoundation" "-framework CoreAudio"
                        "-framework AudioToolbox" "-framework AudioUnit")
else()
  find_package(Threads REQUIRED)
  target_link_libraries(yadenoise PRIVATE m Threads::Threads ${CMAKE_DL_LIBS})
  target_link_options(yadenoise PRIVATE -Wl,--no-undefined)
  # loads on old distros too (glibc >= 2.17), as libyartty
  option(YADN_GLIBC_COMPAT "bind old glibc symbol versions (Linux x86-64)" ON)
  if(YADN_GLIBC_COMPAT AND CMAKE_SIZEOF_VOID_P EQUAL 8 AND CMAKE_SYSTEM_PROCESSOR MATCHES "x86_64|AMD64")
    target_compile_options(yadenoise PRIVATE -include ${CMAKE_CURRENT_SOURCE_DIR}/../ionotty/compat/glibc_compat.h)
    target_link_options(yadenoise PRIVATE -Wl,--no-as-needed -l:libpthread.so.0 -l:libdl.so.2 -Wl,--as-needed)
  endif()
endif()

if(YADN_TESTS)
  add_executable(test_yadenoise test_yadenoise.c)
  target_link_libraries(test_yadenoise PRIVATE yadenoise)
  if(NOT WIN32)
    target_link_libraries(test_yadenoise PRIVATE m)
  endif()
endif()
