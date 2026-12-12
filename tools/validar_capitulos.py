#!/usr/bin/env python3
"""Auditoría de fichas FDE. Solo lee archivos; no modifica el proyecto.

Uso: python tools/validar_capitulos.py docs/dias/capitulo01.json docs/dias/capitulo02.json
"""
import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]


def validate(path: pathlib.Path) -> list[str]:
    issues = []
    data = json.loads(path.read_text(encoding="utf-8"))
    days = data.get("dias", [])
    chapter = data.get("capitulo")
    if len(days) != 7:
        issues.append(f"{path}: capítulo {chapter}: se esperaban 7 días; hay {len(days)}")
    expected = [(chapter - 1) * 7 + i for i in range(1, 8)] if isinstance(chapter, int) else []
    ids = []
    for day in days:
        ident = str(day.get("id", ""))
        ids.append(ident)
        for key in ("titulo_roadmap", "sitio", "objeto", "prueba", "leccion", "evidencias_requeridas", "pista_siguiente"):
            if not day.get(key):
                issues.append(f"{path}: {ident}: falta {key}")
        if day.get("pista_siguiente", "").strip().lower().startswith("pendiente"):
            issues.append(f"{path}: {ident}: pista siguiente pendiente (permitido solo como borrador)")
        background = day.get("fondo", {})
        asset = background.get("archivo")
        if background.get("estado") == "implementado" and not asset:
            issues.append(f"{path}: {ident}: fondo implementado sin ruta de archivo")
        if asset and background.get("estado") == "implementado" and not (ROOT / asset).is_file():
            issues.append(f"{path}: {ident}: fondo declarado implementado no encontrado: {asset}")
        lesson = day.get("leccion", {})
        if lesson.get("estado") == "escrita":
            for key in ("voz", "subtitulos"):
                ref = lesson.get(key)
                if ref and not (ROOT / ref).is_file():
                    issues.append(f"{path}: {ident}: {key} declarado pero no encontrado: {ref}")
    if expected and ids != [f"{i:03d}" for i in expected]:
        issues.append(f"{path}: IDs no consecutivos: {ids}, esperados {expected}")
    sites = [(d.get("sitio") or {}).get("estancia") for d in days]
    if len(set(sites)) != len(sites):
        issues.append(f"{path}: hay estancias repetidas; revisar regla 'un día, un sitio'")
    return issues


def main() -> int:
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    all_issues = []
    for arg in sys.argv[1:]:
        path = pathlib.Path(arg)
        if not path.exists():
            all_issues.append(f"Archivo no encontrado: {path}")
            continue
        try:
            all_issues.extend(validate(path))
        except (ValueError, KeyError, TypeError) as error:
            all_issues.append(f"{path}: JSON inválido: {error}")
    if all_issues:
        for issue in all_issues:
            print("AVISO:", issue)
        return 1
    print("OK: fichas válidas y recursos declarados localizables.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
