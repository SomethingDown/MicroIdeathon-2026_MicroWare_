using Godot;
using System;

public partial class FileUtils : Node
{
    
    //Claude stuff
    public static void LoadDirectory<T>(string directory, Action<T> on_loaded) where T : Resource
    {
        using DirAccess dir = DirAccess.Open(directory);
        if (dir == null)
        {
            GD.PushError($"Could not open directory: {directory} (err: {DirAccess.GetOpenError()})");
            return;
        }

        dir.ListDirBegin();
        string file_name;
        while ((file_name = dir.GetNext()) != "")
        {
            if (dir.CurrentIsDir())
                continue;

            // Exported builds store resources as "<name>.remap" pointing at the real .import path.
            // Strip that suffix so we load the logical resource path, not the remap file itself.
            if (file_name.EndsWith(".remap"))
                file_name = file_name.Substring(0, file_name.Length - ".remap".Length);

            // Skip Godot's own import metadata / non-resource files
            if (file_name.EndsWith(".import"))
                continue;

            string full_path = $"{directory}/{file_name}";

            if (!ResourceLoader.Exists(full_path))
            {
                GD.PushWarning($"Resource not found: {full_path}");
                continue;
            }

            T resource = GD.Load<T>(full_path);
            if (resource == null)
            {
                GD.PushWarning($"Failed to load: {full_path}");
                continue;
            }

            on_loaded.Invoke(resource);
        }
        dir.ListDirEnd();
    }

}
