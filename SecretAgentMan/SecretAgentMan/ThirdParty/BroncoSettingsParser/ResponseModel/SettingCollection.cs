// Source included from BroncoSettingsParser; see ThirdParty/README.md. Adapted for .NET Framework 4.8.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace BroncoSettingsParser.ResponseModel;

public class SettingCollection
{
    private readonly Dictionary<string, string> _settings;

    public SettingCollection()
    {
        _settings = new Dictionary<string, string>();
    }

    public int Count =>
        _settings.Count;

    public bool HasSetting(string settingName) =>
        _settings.ContainsKey(settingName);

    public Setting? GetSetting(string key) =>
        _settings.TryGetValue(key, out var value) ? new Setting(key, value) : null;

    public string? TryGetValue(string key) =>
        _settings.TryGetValue(key, out var value) ? value : null;

    public string GetValue(string key) =>
        _settings[key];

    internal bool Set(Setting setting)
    {
        if (_settings.ContainsKey(setting.Name)) return false;
        _settings.Add(setting.Name, setting.Value);
        return true;
    }

    internal void SetOrFail(Setting setting)
    {
        if (!Set(setting))
            throw new ArgumentException($"Setting exists: {setting.Name}");
    }

    public Setting this[int index]
    {
        get
        {
            var item = _settings.ElementAt(index);
            return new Setting(item.Key, item.Value);
        }
    }
}