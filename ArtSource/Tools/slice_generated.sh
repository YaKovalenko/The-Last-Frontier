#!/usr/bin/env bash
# Slices The_Last_Frontier_Complete_ArtPack/ArtSource/Generated into Unity-ready sprites.
set -e
S="$(cd "$(dirname "$0")/../Generated" && pwd)"
A="$(cd "$(dirname "$0")/../../The Last Frontier/Assets/RoboConvoy/Art" && pwd)"
mkdir -p "$A/Convoy/Standard" "$A/Convoy/WeakPoint" "$A/Turret/Head" "$A/Level" "$A/Reactor/Gen" "$A/VFX/Gen" "$A/Markers"
ff(){ ffmpeg -v error -y "$@"; }

# 16-direction sheets: 1254 -> 1024, 4x4 cells of 256
grid16(){ src=$1; dir=$2; name=$3
  for i in $(seq 0 15); do x=$(( (i%4)*256 )); y=$(( (i/4)*256 ))
    ff -i "$S/$src" -vf "scale=1024:1024:flags=lanczos,crop=256:256:$x:$y" "$dir/${name}_$(printf %02d $i).png"; done; }
grid16 robot_standard_16.png "$A/Convoy/Standard" Standard
grid16 robot_weak_16.png "$A/Convoy/WeakPoint" WeakPoint
grid16 turret_head_16.png "$A/Turret/Head" Head

ff -i "$S/turret_base.png" -vf "scale=512:512:flags=lanczos" "$A/Turret/base_gen.png"
ff -i "$S/weak_brackets.png" -vf "scale=256:256:flags=lanczos" "$A/Markers/weak_brackets.png"
ff -i "$S/connector.png" -vf "scale=256:-1:flags=lanczos" "$A/Convoy/connector_gen.png"

# Level
ff -i "$S/bg_environment.png" -vf "scale=1080:1920:flags=lanczos" "$A/Level/bg_environment.png"
# road sheet 1448x1086 (preview 800 wide => x1.81)
ff -i "$S/road_assets_sheet.png" -vf "crop=1150:330:148:134" "$A/Level/road_tile.png"
ff -i "$S/road_assets_sheet.png" -vf "crop=200:180:200:670" "$A/Level/road_arrow.png"
ff -i "$S/road_assets_sheet.png" -vf "crop=600:390:633:572" "$A/Level/road_cap.png"

# Reactor sheet 1536x1024 (preview x1.92)
r(){ ff -i "$S/reactor_parts_sheet.png" -vf "crop=$1:$2:$3:$4" "$A/Reactor/Gen/$5.png"; }
r 380 300 70 160 pad
r 470 460 530 15 housing
r 270 250 1145 155 core
r 420 360 270 560 glow
r 490 460 800 515 breached

# VFX sheet 1536x1024 (preview x1.92): square cells centred on each frame
v(){ ff -i "$S/vfx_sheet.png" -vf "crop=$3:$4:$(( $1*192/100 - $3/2 )):$(( $2*192/100 - $4/2 )),pad=$3:$3:0:($3-$4)/2:color=black@0" "$A/VFX/Gen/$5.png"; }
ff -i "$S/vfx_sheet.png" -vf "crop=96:176:227:12" "$A/VFX/Gen/projectile.png"
n=0; for p in 385:155 485:155 595:155 705:155 390:245 490:245 600:245 710:245; do v ${p%:*} ${p#*:} 228 168 explosion_$(printf %02d $n); n=$((n+1)); done
n=0; for p in 125:352 290:352 465:355 650:355 120:465 290:465 465:465 650:465; do v ${p%:*} ${p#*:} 360 212 shockwave_$(printf %02d $n); n=$((n+1)); done
n=0; for p in 310:50 410:52 505:58 600:62; do v ${p%:*} ${p#*:} 190 110 muzzle_$(printf %02d $n); n=$((n+1)); done
n=0; for p in 75:168 155:165 240:162 75:243 155:240 240:240; do v ${p%:*} ${p#*:} 160 140 hit_$(printf %02d $n); n=$((n+1)); done
echo sliced
