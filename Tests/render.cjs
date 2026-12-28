const {chromium}=require('playwright-core');
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/google-chrome',args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
 try{
 const page=await browser.newPage({viewport:{width:1280,height:800}});
 page.on('pageerror',e=>console.log(e.message.slice(0,250)));
 page.on('dialog',async d=>{console.log(d.message().slice(0,200));await d.dismiss()});
 page.on('console',m=>{if(/error|exception|failed|missing/i.test(m.text()))console.log(m.text().slice(0,220))});
 await page.goto('http://127.0.0.1:8123/');
 await page.waitForSelector('#unity-loading-bar',{state:'hidden',timeout:90000});
 await page.waitForTimeout(7000);
 const canvas=page.locator('canvas');
 await canvas.screenshot({path:process.argv[2]+'.png'});
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
