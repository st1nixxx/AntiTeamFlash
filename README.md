<p align="center">
  <img src="https://cdn.swiftlys2.net/branding/text/v1_brand_color.png" alt="Swiftly Logo">
</p>

<h2 align="center">AntiTeamFlash</h2>

<p align="center">A simple AntiTeamFlash plugin made for SwiftlyS2.</p>

<p align="center">
  <img src="https://img.shields.io/badge/build-passing-brightgreen" alt="Build Status">
  <img src="https://img.shields.io/github/downloads/St1nixx/AntiTeamFlash/total" alt="Downloads">
  <img src="https://img.shields.io/github/stars/St1nixx/AntiTeamFlash" alt="Stars">
  <img src="https://img.shields.io/badge/license-MIT-blue" alt="License">
</p>

## AntiTeamFlash

A SwiftlyS2 plugin that prevents teammates from blinding each other with flashbang grenades.

## Configuration

After you start the plugin once, the configuration file will be generated inside `addons/swiftlys2/configs/plugins/AntiTeamFlash/resources/config.jsonc`.

The structure looks like this

```jsonc
{
  "Main": {
    "Enabled": true,
    "FlashOwner": true,
    "AccessPermission": ""
  }
}
```

- Change `Enabled` to `false` to disable the plugin.
- Change `FlashOwner` to `false` if you don't want the flash thrower to be blinded by their own flash.
- Change `AccessPermission` to a permission string (e.g., `"antiteamflash.vip"`) to restrict protection to players with that permission.
