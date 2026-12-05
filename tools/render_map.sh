#!/usr/bin/env bash
# Renders docs/map/overview_map.txt (ASCII tiles) into a pixel-art SVG.
# Usage: tools/render_map.sh [input.txt] [output.svg]
set -euo pipefail
cd "$(dirname "$0")/.."
IN="${1:-docs/map/overview_map.txt}"
OUT="${2:-docs/map/overview_map.svg}"

awk '
function r(x, y, w, h, c) { printf "<rect x=\"%d\" y=\"%d\" width=\"%d\" height=\"%d\" fill=\"%s\"/>", X+x, Y+y, w, h, c }
function grass()  { r(0,0,16,16,"#8fcf6a"); if ((cx+cy)%3==0) r(4,10,2,2,"#76b955"); else if ((cx+cy)%3==1) r(10,4,2,2,"#76b955") }
function path()   { r(0,0,16,16,"#e6c98f"); if ((cx*7+cy)%4==0) r(5,9,2,2,"#cfae6f"); if ((cx+cy*5)%5==0) r(11,3,2,2,"#cfae6f") }
function water()  { r(0,0,16,16,"#5aa9e6"); if ((cx+cy)%2==0) r(2,5,5,2,"#9fd3f7"); else r(9,10,5,2,"#9fd3f7") }
function ash()    { r(0,0,16,16,"#7b6656"); if ((cx+cy)%2==0) r(9,4,3,2,"#5e4b40"); else r(3,11,3,2,"#5e4b40") }
function gravel() { r(0,0,16,16,"#bdb6a8"); if ((cx+cy)%2==0) r(4,4,2,2,"#a39b8c"); else r(10,10,2,2,"#a39b8c") }
function sky()    { r(0,0,16,16,"#cfe8ff") }
function tile(t) {
  X = cx*16; Y = cy*16 + TOP
  if (t==".") grass()
  else if (t=="T") { grass(); r(2,1,12,10,"#3f8f4a"); r(4,3,4,3,"#5fb05a"); r(6,11,4,5,"#7a4e2d") }
  else if (t=="*") { grass(); r(6,6,4,4,"#f48fb1"); r(7,7,2,2,"#fff176") }
  else if (t=="H") { grass(); r(1,2,14,6,"#c0504d"); r(3,8,10,7,"#f3e3c3"); r(7,11,3,4,"#7a4e2d"); r(4,10,2,2,"#9fd3f7") }
  else if (t=="S") { path(); r(5,2,2,12,"#5d4037"); r(7,2,6,5,"#ffd54f") }
  else if (t==":") path()
  else if (t=="~") water()
  else if (t=="o") { water(); r(3,3,10,10,"#b0a89a"); r(4,4,4,3,"#d6cfc2") }
  else if (t=="x") ash()
  else if (t=="^") { ash(); r(4,5,8,9,"#ff7043"); r(6,3,4,3,"#ff7043"); r(6,8,4,5,"#ffca28") }
  else if (t=="#") { r(0,0,16,16,"#8d8f96"); r(0,0,8,8,"#9fa1a8"); r(8,8,8,8,"#6e7078") }
  else if (t=="_") gravel()
  else if (t=="R") { gravel(); r(2,3,12,11,"#75777f"); r(4,5,4,3,"#9a9ca4") }
  else if (t=="c") { sky(); if ((cx+cy)%3==0) { r(3,6,10,4,"#ffffff"); r(5,4,5,2,"#ffffff") } }
  else if (t=="w") { sky(); r(1,4,10,1,"#ffffff"); r(5,8,10,1,"#ffffff"); r(2,12,8,1,"#ffffff") }
  else if (t=="=") { sky(); r(0,4,16,1,"#6d4c41"); r(0,6,16,5,"#a1704a"); r(4,6,1,5,"#7a5235"); r(11,6,1,5,"#7a5235"); r(0,12,16,1,"#6d4c41") }
  else if (t=="G") { grass(); r(0,0,16,12,"#f8a5c2"); r(3,2,5,4,"#fcd0e0"); r(6,10,4,6,"#7a4e2d") }
  else if (t=="E") { path(); r(6,2,4,12,"#ffd54f"); r(2,6,12,4,"#ffd54f"); r(7,7,2,2,"#fff8e1") }
  else { r(0,0,16,16,"#ff00ff") }
}
function label(x, txt, col) {
  printf "<text x=\"%d\" y=\"18\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"11\" font-weight=\"bold\" fill=\"%s\">%s</text>\n", x, col, txt
}
function tag(tx, ty, txt) {
  printf "<rect x=\"%d\" y=\"%d\" width=\"%d\" height=\"12\" rx=\"2\" fill=\"#3b2f2f\" opacity=\"0.85\"/>", tx*16+8-length(txt)*3.5-3, ty*16+TOP-14, length(txt)*7+6
  printf "<text x=\"%d\" y=\"%d\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"10\" fill=\"#fff8e1\">%s</text>\n", tx*16+8, ty*16+TOP-5, txt
}
{ rows[NR-1] = $0; if (length($0) > W) W = length($0) }
END {
  TOP = 28; H = NR
  printf "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 %d %d\" width=\"%d\" height=\"%d\" shape-rendering=\"crispEdges\">\n", W*16, H*16+TOP, W*32, (H*16+TOP)*2
  printf "<rect width=\"100%%\" height=\"100%%\" fill=\"#3b2f2f\"/>\n"
  # zone headers: name|first col|last col|colour
  n = split("0 Meadow Home|0|8|#a5d6a7;1 Whisper River|9|14|#90caf9;2 Ember Woods|15|23|#ffab91;3 Boulder Pass|24|31|#cfd8dc;4 Windy Cliffs|32|39|#e1f5fe;5 Summit|40|47|#f8bbd0", Z, ";")
  for (i = 1; i <= n; i++) { split(Z[i], f, "|"); label((f[2]+f[3]+1)*8, f[1], f[4]) }
  for (cy = 0; cy < H; cy++) {
    line = rows[cy]
    for (cx = 0; cx < W; cx++) {
      t = substr(line, cx+1, 1); if (t == "") t = "."
      tile(t); if (t=="S") { sx=cx; sy=cy } if (t=="E") { ex=cx; ey=cy }
    }
    printf "\n"
  }
  # zone separators
  split("9 15 24 32 40", sep, " ")
  for (i in sep) printf "<rect x=\"%d\" y=\"%d\" width=\"1\" height=\"%d\" fill=\"#3b2f2f\" opacity=\"0.35\"/>\n", sep[i]*16, TOP, H*16
  tag(sx, sy, "START"); tag(ex, ey, "GOAL")
  print "</svg>"
}' "$IN" > "$OUT"
echo "Wrote $OUT"
