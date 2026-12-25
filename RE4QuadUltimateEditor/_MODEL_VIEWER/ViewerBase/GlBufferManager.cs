using System;
using System.Collections.Concurrent;

namespace ViewerBase
{
    public static class GlBufferManager
    {
        private static ConcurrentQueue<Action> _ProcessUnloadActions = new ConcurrentQueue<Action>();

        public static void ProcessUnloadActions() 
        {
            while (!_ProcessUnloadActions.IsEmpty)
            {
                if (_ProcessUnloadActions.TryDequeue(out Action action))
                {
                    action?.Invoke();
                }
            }
        }

        public static void AddUnloadAction(Action action) 
        {
            _ProcessUnloadActions.Enqueue(action);
        }
    }
}
