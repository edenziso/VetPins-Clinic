python3 -m http.server 8799 --bind 127.0.0.1 --directory Hosting/public >web/tests/http.log 2>&1 & server=$!
"/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" --headless --user-data-dir="/private/tmp/vp-guest-$$" --enable-unsafe-swiftshader --window-size=1280,720 --remote-debugging-port=9323 http://127.0.0.1:8799/ >web/tests/chrome.log 2>&1 & browser=$!
trap 'kill $server $browser' EXIT
node web/tests/guest.mjs "$1" > "web/tests/$1.log";tail -8 "web/tests/$1.log"
