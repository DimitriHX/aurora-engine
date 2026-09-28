using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Aurora.Engine.Assets;

public class AssetManager : IDisposable
{
    private readonly ContentManager _content;
    private readonly Dictionary<string, object> _cache = new();

    public AssetManager(ContentManager content)
    {
        _content = content;
    }

    public T Load<T>(string assetName) where T : class
    {
        if (_cache.TryGetValue(assetName, out object? cached) && cached is T typedCached)
        {
            return typedCached;
        }

        T asset = _content.Load<T>(assetName);
        _cache[assetName] = asset;
        return asset;
    }

    public Texture2D LoadTexture(string assetName)
    {
        return Load<Texture2D>(assetName);
    }

    public void Unload()
    {
        _cache.Clear();
        _content.Unload();
    }

    public void Dispose()
    {
        Unload();
        _content.Dispose();
        GC.SuppressFinalize(this);
    }
}