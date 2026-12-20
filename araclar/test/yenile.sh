S=${S:-/tmp/smoke-kok}
cd /home/user/onlinedavetiye && tar --exclude=App_Data --exclude=bin --exclude=obj --exclude=.git -cf - . | (cd $S/smoke/onlinedavetiye && tar xf -)
pkill -f "dotnet run"; pkill -f DavetiyeWeb; sleep 1
cd $S/smoke/onlinedavetiye && (ASPNETCORE_URLS=http://127.0.0.1:5203 nohup dotnet run -c Release > $S/sunucu.log 2>&1 &)
for i in $(seq 1 60); do sleep 3; curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:5203/ 2>/dev/null | grep -q 200 && { echo hazir; exit 0; }; done; echo zamanasimi; tail -20 $S/sunucu.log
