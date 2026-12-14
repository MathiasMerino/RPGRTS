const http2=require('node:http2');
let input='';process.stdin.setEncoding('utf8');process.stdin.on('data',d=>input+=d);
process.stdin.on('end',()=>{const {url}=JSON.parse(input);const u=new URL(url);if(u.protocol!=='https:')throw Error('HTTPS required');
const session=http2.connect(u.origin);const timer=setTimeout(()=>{console.error('HTTP2 timeout');session.destroy();process.exitCode=1},90000);
session.on('error',()=>{clearTimeout(timer);console.error('HTTP2 connection failed');process.exitCode=1});
const request=session.request({':method':'GET',':path':u.pathname+u.search});let status=0;
request.on('response',h=>{status=h[':status'];if(status!==200){console.error('HTTP '+status);request.close();session.close();clearTimeout(timer);process.exitCode=1;}});
request.on('data',data=>{if(status===200)process.stdout.write(data)});request.on('end',()=>{clearTimeout(timer);session.close()});request.on('error',()=>{clearTimeout(timer);session.close();process.exitCode=1});request.end();
});