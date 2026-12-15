using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Vision
{
    public static class TaskUtils
    {
        /// <summary>
        /// 【同步】轮询等待条件成立（会阻塞当前线程，超时抛异常，支持取消）
        /// 切勿在 WinForms 的 UI 线程直接调用，否则界面会卡死。
        /// </summary>
        /// <param name="condition">判断条件（返回 true 则结束等待）</param>
        /// <param name="ct">取消令牌</param>
        /// <param name="timeoutMs">超时时间(毫秒)，-1 表示无限等待</param>
        /// <param name="errorMsg">超时抛出的异常信息</param>
        /// <param name="pollingIntervalMs">轮询间隔(毫秒)，默认 10ms</param>
        public static void Wait(Func<bool> condition, CancellationToken ct, int timeoutMs = 5000, string errorMsg = "等待超时", int pollingIntervalMs = 10)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (!ct.IsCancellationRequested)
            {
                // 1. 判断是否超时
                if (timeoutMs != -1 && sw.ElapsedMilliseconds > timeoutMs)
                {
                    throw new TimeoutException(errorMsg);
                }

                // 2. 判断条件是否满足
                if (condition())
                {
                    return;
                }

                // 3. 短暂休眠，防止 CPU 占用过高（同步阻塞）
                Thread.Sleep(pollingIntervalMs);
            }

            // 4. 如果退出了循环，说明触发了取消
            ct.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// 【异步】轮询等待条件成立（不阻塞 UI，超时抛异常，支持取消）
        /// 在 WinForms / WPF 中请优先使用此方法。
        /// </summary>
        /// <param name="condition">判断条件（返回 true 则结束等待）</param>
        /// <param name="ct">取消令牌</param>
        /// <param name="timeoutMs">超时时间(毫秒)，-1 表示无限等待</param>
        /// <param name="errorMsg">超时抛出的异常信息</param>
        /// <param name="pollingIntervalMs">轮询间隔(毫秒)，默认 10ms</param>
        public static async Task WaitAsync(Func<bool> condition, CancellationToken ct, int timeoutMs = 5000, string errorMsg = "等待超时", int pollingIntervalMs = 10)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (!ct.IsCancellationRequested)
            {
                // 1. 判断是否超时
                if (timeoutMs != -1 && sw.ElapsedMilliseconds > timeoutMs)
                {
                    throw new TimeoutException(errorMsg);
                }

                // 2. 判断条件是否满足
                if (condition())
                {
                    return;
                }

                // 3. 异步等待，不阻塞线程（注意：必须传入 ct）
                await Task.Delay(pollingIntervalMs, ct);
            }

            // 4. 如果退出了循环，说明触发了取消
            ct.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// 【异步】轮询等待条件成立（不阻塞 UI，超时返回false，支持取消）
        /// </summary>
        /// <param name="condition">轮询条件</param>
        /// <param name="timeoutMs">超时时间</param>
        /// <param name="pollingIntervalMs">轮询间隔</param>
        /// <returns></returns>
        public static async Task<bool> WaitResultAsync(Func<bool> condition, int timeoutMs, int pollingIntervalMs = 10)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds <= timeoutMs)
            {
                if (condition()) return true; // 条件满足
                await Task.Delay(pollingIntervalMs);
            }
            return false; // 超时未满足
        }

        /// <summary>
        /// 【异步】轮询等待条件成立（超时或取消时不报错，直接静默返回）
        /// 适用于：不需要知道为什么结束，只要结束就行（比如关闭设备时的安全清理动作）。
        /// </summary>
        public static async Task WaitSilentlyAsync(Func<bool> condition, int timeoutMs, CancellationToken ct, int pollingIntervalMs = 10)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (!ct.IsCancellationRequested)
            {
                // 超时了，直接静默返回，不抛异常
                if (sw.ElapsedMilliseconds > timeoutMs)
                {
                    return;
                }

                if (condition())
                {
                    return;
                }

                await Task.Delay(pollingIntervalMs, ct);
            }
        }
    }
}