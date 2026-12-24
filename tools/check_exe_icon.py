#!/usr/bin/env python3
"""Checks that a Windows .exe carries an icon (an RT_GROUP_ICON resource) and a version resource.

Usage: check_exe_icon.py <program.exe>   (needs the pefile package)
CI runs it on the published win-* programs, so a build that lost Assets/AppIcon.ico fails.
"""
import sys

import pefile

RT_ICON, RT_GROUP_ICON, RT_VERSION = 3, 14, 16

pe = pefile.PE(sys.argv[1])
resources = getattr(pe, "DIRECTORY_ENTRY_RESOURCE", None)
kinds = {e.struct.Id for e in resources.entries} if resources else set()
missing = [name for name, kind in (("icon", RT_GROUP_ICON), ("icon images", RT_ICON), ("version", RT_VERSION))
           if kind not in kinds]
if missing:
    sys.exit(f"{sys.argv[1]}: no {', '.join(missing)} resource")
print(f"{sys.argv[1]}: has its icon and version resources")
