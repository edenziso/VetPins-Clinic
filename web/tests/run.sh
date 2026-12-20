python3 -m http.server 8798 --bind 127.0.0.1 --directory web/tests/site >web/tests/http.log 2>&1 & server=$!
"/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" --headless --user-data-dir="/private/tmp/vp-sync-$1" --enable-unsafe-swiftshader --window-size=1280,720 --remote-debugging-port=9322 http://127.0.0.1:8798/ >web/tests/chrome.log 2>&1 & browser=$!
trap 'kill $server $browser' EXIT
node web/tests/browser.mjs "$1" > "web/tests/$1.log";tail -4 "web/tests/$1.log"
