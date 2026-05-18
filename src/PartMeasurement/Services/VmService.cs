using System;
using System.Collections.Generic;
using VM.Core;
using VM.PlatformSDKCS;

namespace PartMeasurement.Services
{
    public class VmService : IDisposable
    {
        private bool _isInitialized;
        private string _currentSolutionPath;

        public event Action<string> OnStatusChanged;
        public event Action<Exception> OnError;

        public bool IsInitialized => _isInitialized;
        public bool IsSolutionLoaded => VmSolution.Instance != null && !string.IsNullOrEmpty(_currentSolutionPath);
        public string CurrentSolutionPath => _currentSolutionPath;

        public bool Initialize()
        {
            try
            {
                if (_isInitialized)
                    return true;

                _isInitialized = true;

                StatusLog("VM SDK初始化成功");
                return true;
            }
            catch (Exception ex)
            {
                StatusLog($"VM SDK初始化失败: {ex.Message}");
                OnError?.Invoke(ex);
                return false;
            }
        }

        public bool LoadSolution(string solutionPath)
        {
            try
            {
                if (!_isInitialized)
                {
                    if (!Initialize())
                        return false;
                }

                VmSolution.Load(solutionPath);
                _currentSolutionPath = solutionPath;

                StatusLog($"方案加载成功: {solutionPath}");
                return true;
            }
            catch (Exception ex)
            {
                StatusLog($"方案加载失败: {ex.Message}");
                OnError?.Invoke(ex);
                return false;
            }
        }

        public bool Run()
        {
            try
            {
                if (!IsSolutionLoaded)
                {
                    StatusLog("请先加载方案文件");
                    return false;
                }

                StatusLog("开始执行测量流程...");
                VmSolution.Instance.Run();
                StatusLog("测量流程执行完成");

                return true;
            }
            catch (Exception ex)
            {
                StatusLog($"执行流程失败: {ex.Message}");
                OnError?.Invoke(ex);
                return false;
            }
        }

        public VmProcedure GetProcedure(string procedureName)
        {
            try
            {
                if (!IsSolutionLoaded)
                    return null;

                return (VmProcedure)VmSolution.Instance[procedureName];
            }
            catch
            {
                return null;
            }
        }

        public string GetOutputString(string procedureName, string outputName)
        {
            try
            {
                var procedure = GetProcedure(procedureName);
                if (procedure == null)
                    return string.Empty;

                return procedure.ModuResult.GetOutputString(outputName).ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        public void Dispose()
        {
            try
            {
                if (VmSolution.Instance != null)
                {
                    VmSolution.Instance.Dispose();
                }

                _isInitialized = false;
                _currentSolutionPath = null;
                StatusLog("VM SDK资源已释放");
            }
            catch
            {
            }
        }

        private void StatusLog(string message)
        {
            OnStatusChanged?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}