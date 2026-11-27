using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.Sincronizacion
{
    public class SyncService
    {
        private readonly string _localSyncPath;
        private readonly string _cloudSyncPath;
        private Timer _syncTimer;
        private bool _isSyncInProgress = false;

        public event EventHandler<SyncEventArgs>? SyncStarted;
        public event EventHandler<SyncCompletedEventArgs>? SyncCompleted;

        public SyncService(string localDbPath, string cloudPath = "")
        {
            _localSyncPath = Path.GetDirectoryName(localDbPath) ?? "";
            _cloudSyncPath = string.IsNullOrEmpty(cloudPath) 
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OpenPOS", "sync")
                : cloudPath;
        }

        public async Task InitializeAsync()
        {
            if (!Directory.Exists(_cloudSyncPath))
                Directory.CreateDirectory(_cloudSyncPath);
        }

        public void StartAutoSync(int intervalMinutes = 5)
        {
            _syncTimer = new Timer(async _ => await SyncAsync(), null, 
                TimeSpan.Zero, TimeSpan.FromMinutes(intervalMinutes));
        }

        public void StopAutoSync()
        {
            _syncTimer?.Dispose();
        }

        public async Task<SyncResult> SyncAsync()
        {
            if (_isSyncInProgress)
                return new SyncResult { Exitoso = false, Mensaje = "Sincronización en progreso" };

            _isSyncInProgress = true;
            SyncStarted?.Invoke(this, new SyncEventArgs(DateTime.Now));

            try
            {
                var changes = DetectLocalChanges();
                await UploadChangesAsync(changes);
                await DownloadChangesAsync();

                var result = new SyncResult 
                { 
                    Exitoso = true, 
                    Mensaje = "Sincronización completada",
                    ChangesUpload = changes.Count,
                    ChangesDownload = 0
                };

                SyncCompleted?.Invoke(this, new SyncCompletedEventArgs(result));
                return result;
            }
            catch (Exception ex)
            {
                var result = new SyncResult 
                { 
                    Exitoso = false, 
                    Mensaje = $"Error en sincronización: {ex.Message}",
                    Exception = ex
                };

                SyncCompleted?.Invoke(this, new SyncCompletedEventArgs(result));
                return result;
            }
            finally
            {
                _isSyncInProgress = false;
            }
        }

        private List<ChangeRecord> DetectLocalChanges()
        {
            var changes = new List<ChangeRecord>();
            var changesFile = Path.Combine(_localSyncPath, "changes.log");
            
            if (File.Exists(changesFile))
            {
                var lines = File.ReadAllLines(changesFile);
                foreach (var line in lines)
                {
                    if (JsonSerializerHelper.TryDeserialize<ChangeRecord>(line, out var change))
                        changes.Add(change);
                }
            }

            return changes;
        }

        private async Task UploadChangesAsync(List<ChangeRecord> changes)
        {
            foreach (var change in changes)
            {
                var filePath = Path.Combine(_cloudSyncPath, $"{change.Id}.json");
                await File.WriteAllTextAsync(filePath, JsonSerializerHelper.Serialize(change));
            }
        }

        private async Task DownloadChangesAsync()
        {
            var localChangesFile = Path.Combine(_localSyncPath, "remote_changes.log");
            
            if (Directory.Exists(_cloudSyncPath))
            {
                var remoteFiles = Directory.GetFiles(_cloudSyncPath, "*.json");
                foreach (var file in remoteFiles)
                {
                    var content = await File.ReadAllTextAsync(file);
                    if (JsonSerializerHelper.TryDeserialize<ChangeRecord>(content, out var change))
                    {
                        await ApplyRemoteChangeAsync(change);
                    }
                }
            }
        }

        private async Task ApplyRemoteChangeAsync(ChangeRecord change)
        {
            switch (change.ChangeType)
            {
                case ChangeType.Insert:
                case ChangeType.Update:
                    await ApplyUpdateAsync(change);
                    break;
                case ChangeType.Delete:
                    await ApplyDeleteAsync(change);
                    break;
            }
        }

        private async Task ApplyUpdateAsync(ChangeRecord change)
        {
            // Implementar lógica de actualización específica según tabla
            await Task.CompletedTask;
        }

        private async Task ApplyDeleteAsync(ChangeRecord change)
        {
            // Implementar lógica de borrado
            await Task.CompletedTask;
        }
    }

    public class ChangeRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string TableName { get; set; } = "";
        public string RecordId { get; set; } = "";
        public ChangeType ChangeType { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Data { get; set; } = "";
        public string UserId { get; set; } = "";
    }

    public enum ChangeType
    {
        Insert,
        Update,
        Delete
    }

    public class SyncResult
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = "";
        public int ChangesUpload { get; set; }
        public int ChangesDownload { get; set; }
        public Exception? Exception { get; set; }
    }

    public class SyncEventArgs : EventArgs
    {
        public DateTime StartTime { get; }
        public SyncEventArgs(DateTime startTime) => StartTime = startTime;
    }

    public class SyncCompletedEventArgs : EventArgs
    {
        public SyncResult Result { get; }
        public SyncCompletedEventArgs(SyncResult result) => Result = result;
    }

    public static class JsonSerializerHelper
    {
        public static string Serialize<T>(T obj) => System.Text.Json.JsonSerializer.Serialize(obj);
        public static bool TryDeserialize<T>(string json, out T? result)
        {
            try
            {
                result = System.Text.Json.JsonSerializer.Deserialize<T>(json);
                return result != null;
            }
            catch
            {
                result = null;
                return false;
            }
        }
    }
}