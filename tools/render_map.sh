#!/usr/bin/env bash
# Renders docs/map/overview_map.txt (side-view ASCII tiles, 16 cols per zone)
# into a pixel-art SVG using the team palette.
# Usage: bash tools/render_map.sh [input.txt] [output.svg]
set -euo pipefail
cd "$(dirname "$0")/.."
IN="${1:-docs/map/overview_map.txt}"
OUT="${2:-docs/map/overview_map.svg}"

awk '
function r(x, y, w, h, c) { printf "<rect x=\"%d\" y=\"%d\" width=\"%d\" height=\"%d\" fill=\"%s\"/>", X+x, Y+y, w, h, c }
function sky() {
  if (z==5 && (cx*7+cy*13)%17==0) r(7,7,2,2,"#f1d492")
}
function rock() {
  if (z==2)      { a="#6e6280"; b="#574d68"; h="#857a98" }
  else if (z==3) { a="#5b4646"; b="#463535"; h="#6e5656" }
  else           { a="#8a6f5a"; b="#6f5848"; h="#9c826c" }
  r(0,0,16,16,a); r(0,0,8,8,h); r(8,8,8,8,b)
}
function tile(t) {
  X = cx*16; Y = cy*16 + TOP; z = int(cx/16)
  if (t==".") sky()
  else if (t=="c") { sky(); if ((cx+cy)%2==0) { r(2,6,12,5,"#eef3f8"); r(5,3,6,3,"#eef3f8") } else { r(0,7,14,4,"#eef3f8"); r(3,5,6,2,"#eef3f8") } }
  else if (t=="S") { sky(); r(0,2,16,12,"#4a4f63"); r(2,0,10,4,"#5e6479"); r(0,12,16,3,"#3a3e4f") }
  else if (t=="z") { sky(); r(8,0,3,6,"#fff176"); r(5,5,6,3,"#fff176"); r(5,8,3,8,"#fff176") }
  else if (t=="+") { sky(); r(7,4,2,8,"#eef3f8"); r(4,7,8,2,"#eef3f8") }
  else if (t=="P") { sky(); r(2,6,12,9,"#eef3f8"); r(4,4,8,3,"#eef3f8"); r(2,13,12,2,"#c9d6e6"); r(5,9,2,2,"#3b4a8c"); r(9,9,2,2,"#3b4a8c"); r(4,11,1,1,"#f4a6b8"); r(11,11,1,1,"#f4a6b8") }
  else if (t=="g") { r(0,0,16,16,"#8a6f5a"); r(0,0,16,5,"#a2b18a"); r(0,5,16,1,"#7f8e68"); r(3,0,2,1,"#c3cfa9"); r(11,0,2,1,"#c3cfa9") }
  else if (t=="#") rock()
  else if (t=="s") { r(0,0,16,16,"#f1d492"); if ((cx+cy)%2==0) r(4,6,2,2,"#d9b973"); else r(10,11,2,2,"#d9b973") }
  else if (t=="~") { r(0,0,16,16,"#73b4ca"); if ((cx+cy)%2==0) r(2,5,5,1,"#a9d6e3"); else r(9,10,5,1,"#a9d6e3"); if (cy>0 && substr(rows[cy-1],cx+1,1)!="~") r(0,0,16,2,"#a9d6e3") }
  else if (t=="-") { sky(); r(0,0,16,5,"#c9a46a"); r(0,5,16,2,"#8a6f5a"); r(2,1,3,1,"#e2c28c") }
  else if (t=="1") orb("#73b4ca","#a9d6e3")
  else if (t=="2") orb("#a2b18a","#c3cfa9")
  else if (t=="3") orb("#f08a3c","#ffd36b")
  else if (t=="4") orb("#eef3f8","#ffffff")
  else if (t=="k") { rock(); r(3,2,1,6,"#2e2a33"); r(4,7,5,1,"#2e2a33"); r(9,7,1,6,"#2e2a33"); r(10,3,3,1,"#2e2a33") }
  else if (t=="K") { sky(); r(5,2,6,14,"#a77fd6"); r(7,0,2,2,"#a77fd6"); r(6,3,2,10,"#d4bdf0"); r(10,5,1,11,"#7f5cb0") }
  else if (t=="H") { sky(); r(0,3,16,5,"#8a4b32"); r(2,1,12,2,"#8a4b32"); r(2,8,12,8,"#f1d492"); r(7,11,3,5,"#6f5848"); r(3,10,3,3,"#ffe28a") }
  else if (t=="f") { sky(); r(6,5,3,3,"#f08a3c"); r(10,10,2,2,"#ffd36b") }
  else if (t=="^") { r(0,0,16,16,"#f08a3c"); r(0,0,16,3,"#ffd36b"); if ((cx+cy)%2==0) r(4,7,4,2,"#ffd36b"); else r(9,10,4,2,"#d4602a") }
  else if (t=="B") { sky(); r(3,10,10,4,"#3a2e2e"); r(6,14,4,2,"#3a2e2e"); r(5,4,6,6,"#f08a3c"); r(7,2,2,3,"#ffd36b") }
  else if (t=="v") { sky(); r(7,0,2,16,"#6b7d4f"); r(3,3,4,2,"#6b7d4f"); r(9,8,4,2,"#6b7d4f"); r(4,12,3,2,"#6b7d4f"); r(2,3,1,1,"#c0504d"); r(13,8,1,1,"#c0504d") }
  else if (t=="L") { sky(); r(0,0,16,16,"#7fae5a"); if ((cx+cy)%2==0) r(3,3,5,4,"#a2b18a"); else r(9,8,4,4,"#5f8f45") }
  else if (t=="T") { sky(); r(4,0,8,16,"#7a5235"); r(5,0,2,16,"#8f6444") }
  else if (t=="|") { sky(); r(3,0,10,16,"#a9d6e3"); r(5,(cy*5)%12,2,4,"#ffffff"); r(9,(cy*3+6)%12,2,4,"#ffffff") }
  else if (t=="w") { sky(); r(3,(cy*4)%10,1,6,"#ffffff"); r(8,(cy*4+5)%10,1,6,"#ffffff"); r(12,(cy*4+2)%10,1,6,"#ffffff") }
  else if (t=="C") { r(0,0,16,16,"#eef3f8"); if (cy>0 && substr(rows[cy+1],cx+1,1)!="C") r(0,12,16,4,"#c9d6e6") }
  else if (t=="E") { r(0,0,16,16,"#eef3f8"); r(2,4,5,5,"#f4a6b8"); r(9,4,5,5,"#f4a6b8"); r(3,8,10,4,"#f4a6b8"); r(6,12,4,2,"#f4a6b8"); r(4,5,2,2,"#fcd0e0") }
  else r(0,0,16,16,"#ff00ff")
}
function orb(c, hl) { sky(); r(3,3,10,10,hl); r(4,4,8,8,c); r(5,5,3,3,hl); r(1,7,2,2,hl); r(13,7,2,2,hl); r(7,1,2,2,hl); r(7,13,2,2,hl) }
function label(x, txt, col) {
  printf "<text x=\"%d\" y=\"19\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"12\" font-weight=\"bold\" fill=\"%s\">%s</text>\n", x, col, txt
}
function tag(tx, ty, txt) {
  w = length(txt)*7+8
  printf "<rect x=\"%d\" y=\"%d\" width=\"%d\" height=\"13\" rx=\"2\" fill=\"#2b2f45\" opacity=\"0.9\"/>", tx*16+8-w/2, ty*16+TOP-15, w
  printf "<text x=\"%d\" y=\"%d\" text-anchor=\"middle\" font-family=\"monospace\" font-size=\"10\" fill=\"#f1d492\">%s</text>\n", tx*16+8, ty*16+TOP-5, txt
}
{ rows[NR-1] = $0; if (length($0) > W) W = length($0) }
END {
  TOP = 28; H = NR
  split("#4b5470 #9fcfdf #8f8fc4 #e59a6a #8fc6dc #3b4a8c", SKYT, " "); split("#6c7896 #bfe0ea #b3b0d9 #f1c48a #bfe0ea #5a63a8", SKYB, " ")
  for (i = 1; i <= 6; i++) { SKYT[i-1] = SKYT[i]; SKYB[i-1] = SKYB[i] }
  printf "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 %d %d\" width=\"%d\" height=\"%d\" shape-rendering=\"crispEdges\">\n", W*16, H*16+TOP, W*16, H*16+TOP
  printf "<rect width=\"100%%\" height=\"100%%\" fill=\"#2b2f45\"/>\n<defs>"
  for (i = 0; i < 6; i++) printf "<linearGradient id=\"sky%d\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"%s\"/><stop offset=\"1\" stop-color=\"%s\"/></linearGradient>", i, SKYT[i], SKYB[i]
  printf "</defs>\n"
  for (i = 0; i < 6; i++) printf "<rect x=\"%d\" y=\"%d\" width=\"256\" height=\"%d\" fill=\"url(#sky%d)\"/>\n", i*256, TOP, H*16, i
  n = split("0 Crash Site Shore|#eef3f8;1 Tide Pools - WATER|#73b4ca;2 Crystal Hollow - EARTH|#a2b18a;3 Ember Peak - FIRE|#f08a3c;4 Skyroot Isle - AIR|#eef3f8;5 Cloud Home|#f4a6b8", Z, ";")
  for (i = 1; i <= n; i++) { split(Z[i], f, "|"); label((i-1)*256+128, f[1], f[2]) }
  for (cy = 0; cy < H; cy++) {
    for (cx = 0; cx < W; cx++) {
      t = substr(rows[cy], cx+1, 1); if (t == "") t = "."
      tile(t)
      if (t=="P") { px=cx; py=cy } else if (t=="E") { ex=cx; ey=cy }
      else if (t ~ /[1-4]/) { ox[t]=cx; oy[t]=cy }
    }
    printf "\n"
  }
  for (i = 1; i < 6; i++) printf "<rect x=\"%d\" y=\"%d\" width=\"1\" height=\"%d\" fill=\"#2b2f45\" opacity=\"0.4\"/>\n", i*256, TOP, H*16
  tag(px, py, "START: Nim lands"); tag(ex, ey, "GOAL: cloud family")
  tag(ox[1], oy[1], "Water"); tag(ox[2], oy[2], "Earth"); tag(ox[3], oy[3], "Fire"); tag(ox[4], oy[4], "Air")
  print "</svg>"
}' "$IN" > "$OUT"
echo "Wrote $OUT"
