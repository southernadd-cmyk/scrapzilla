const {chromium}=require('playwright-core');
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/google-chrome',args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
 try{
 const page=await browser.newPage({viewport:{width:1280,height:800}});
 page.on('pageerror',e=>console.log(e.message.slice(0,250)));
 page.on('dialog',async d=>{console.log(d.message().slice(0,200));await d.dismiss()});
 let faults=0;
 page.on('console',m=>{if(/NullReferenceException|IndexOutOfRangeException|ArgumentException/.test(m.text()))faults++;if(/error|exception|failed|missing/i.test(m.text()))console.log(m.text().slice(0,220))});
 await page.goto('http://127.0.0.1:8123/');
 await page.waitForSelector('#unity-loading-bar',{state:'hidden',timeout:90000});
 await page.waitForTimeout(7000);
 const canvas=page.locator('canvas');
 await canvas.screenshot({path:process.argv[2]+'.png'});
 const choose=async (x,name,ms)=>{
   const box=await canvas.boundingBox();
   await page.mouse.click(box.x+box.width*x,box.y+box.height*.88);
   await page.waitForTimeout(ms);
   await canvas.screenshot({path:name+'.png'});
 };
 await choose(.14,'routes',850);
 await choose(.14,'wreck',4500);
 await choose(.23,'impact',900);
 await page.waitForTimeout(3900);
 await canvas.screenshot({path:'reward.png'});
 await choose(.38,'rival',900);
 await choose(.23,'start',1500);
 await page.waitForTimeout(12000);
 await canvas.screenshot({path:'fight.png'});
 await choose(.62,'counter',3500);
 await page.keyboard.press('Enter',{delay:300});
 await page.waitForTimeout(3500);
 await canvas.screenshot({path:'next.png'});
 await page.reload();
 await page.waitForSelector('#unity-loading-bar',{state:'hidden',timeout:90000});
 await page.waitForTimeout(6000);
 await choose(.87,'controls',750);
 await choose(.1,'manual',750);
 await choose(.9,'bay',750);
 const key=async code=>{await page.keyboard.press(code,{delay:280});await page.waitForTimeout(500)};
 await key('Space');await key('Enter');await key('Enter');
 await page.waitForTimeout(3000);
 await canvas.screenshot({path:'manual-start.png'});
 await key('Space');await key('Space');await key('Enter');
 await page.waitForTimeout(3500);
 await canvas.screenshot({path:'manual-counter.png'});
 if(faults)throw Error('Unity runtime exceptions '+faults);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
