// YA-CONTEST — GPL-3.0-or-later
// Stampa in PDF i manuali HTML prodotti da md2html.py, con Chromium (Playwright), numeri di pagina in basso.
// Uso: node tools/manuale/pdf.js file.html file.pdf [...coppie]
const { chromium } = require('playwright');
(async () => {
  const a = process.argv.slice(2);
  const b = await chromium.launch();
  const p = await b.newPage();
  for (let i = 0; i + 1 < a.length; i += 2) {
    await p.goto('file://' + require('path').resolve(a[i]));
    await p.pdf({ path: a[i + 1], format: 'A4', printBackground: true, displayHeaderFooter: true,
      headerTemplate: '<span></span>',
      footerTemplate: '<div style="font-size:8px;width:100%;text-align:center;color:#777"><span class="pageNumber"></span> / <span class="totalPages"></span></div>',
      margin: { top: '16mm', bottom: '18mm', left: '14mm', right: '14mm' } });
    console.log(a[i + 1]);
  }
  await b.close();
})();
