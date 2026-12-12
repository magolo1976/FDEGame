#!/usr/bin/env python3
"""Auditoría estática de los 7 días: catálogo, SVG, audio y escenas.
No requiere Godot. Ejecución: python tools/validate_pilot.py
"""
from __future__ import annotations

import json
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
P = ROOT / "prototype"
errors: list[str] = []
warnings: list[str] = []


def require(path: Path, label: str) -> bool:
    if not path.is_file():
        errors.append(f"{label}: falta {path.relative_to(ROOT)}")
        return False
    if path.stat().st_size == 0:
        errors.append(f"{label}: archivo vacío {path.relative_to(ROOT)}")
        return False
    return True


def check() -> None:
    for name in ("project.godot", "Main.tscn", "Main.cs", "Main.Week.cs", "FDEGame.csproj", "ChapterOneCatalog.cs"):
        require(P / name, "núcleo")
    catalog_path = P / "data" / "chapter01.json"
    if not require(catalog_path, "catálogo"):
        return
    data = json.loads(catalog_path.read_text(encoding="utf-8"))
    if data.get("schema") != "fde-game-chapter/0.2":
        errors.append("catálogo: schema distinto de fde-game-chapter/0.2")
    days = data.get("days")
    if not isinstance(days, list) or len(days) != 7:
        errors.append("catálogo: se requieren exactamente 7 días")
        return
    rooms = []
    for i, day in enumerate(days, start=1):
        id_expected = f"{i:03d}"
        if day.get("id") != id_expected:
            errors.append(f"día {i}: ID esperado {id_expected}")
        for key in ("roadmap_title", "mission", "room", "artifact", "test_family", "next_clue", "background"):
            if not isinstance(day.get(key), str) or not day[key].strip():
                errors.append(f"día {i}: falta {key}")
        rooms.append(day.get("room"))
        if day.get("background") != f"res://art/day{i:02d}.svg":
            errors.append(f"día {i}: ruta de fondo inesperada")
        svg = P / "art" / f"day{i:02d}.svg"
        if require(svg, f"día {i} fondo"):
            try:
                root = ET.parse(svg).getroot()
                if not root.tag.endswith("svg"):
                    errors.append(f"día {i}: no es SVG")
                if not root.get("viewBox"):
                    warnings.append(f"día {i}: SVG sin viewBox")
            except ET.ParseError as exc:
                errors.append(f"día {i}: SVG inválido: {exc}")
        ogg = P / "audio" / f"day{i:02d}.ogg"
        if require(ogg, f"día {i} voz"):
            if ogg.read_bytes()[:4] != b"OggS":
                errors.append(f"día {i}: audio sin cabecera OggS")
        txt = P / "audio" / f"day{i:02d}.txt"
        if require(txt, f"día {i} subtítulos"):
            if len(txt.read_text(encoding="utf-8").strip()) < 50:
                warnings.append(f"día {i}: subtítulos demasiado breves")
        if i >= 2:
            if not (P / f"Day{i:02d}.cs").is_file():
                # Los motores de laboratorio pueden estar organizados en otro archivo.
                warnings.append(f"día {i}: comprobar ubicación de implementación del laboratorio")
    if len(set(rooms)) != 7:
        errors.append("catálogo: se repiten estancias")
    for day in days[:-1]:
        if not re.search(r"fragmento\\s+0?\\d{2,3}", day.get("next_clue", ""), re.I):
            warnings.append(f"pista de {day.get('id')}: no identifica fragmento explícitamente")
    if not (P / "tools" / "Capture.gd").is_file():
        errors.append("falta script de capturas reales")


if __name__ == "__main__":
    try:
        check()
    except (OSError, ValueError, KeyError, TypeError) as exc:
        errors.append(f"Error de validación: {exc}")
    for warning in warnings:
        print("AVISO:", warning)
    for error in errors:
        print("ERROR:", error)
    print(f"Piloto: {len(errors)} errores; {len(warnings)} avisos.")
    sys.exit(1 if errors else 0)
