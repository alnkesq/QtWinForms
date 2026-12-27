using System;
using System.Collections.Generic;
using System.Text;

namespace System.Windows.Forms
{
    public static class ControlMutationExtensions
    {
        public static IDisposable SuspendPainting(this ISupportSuspendPainting target)
        {
            return new SuspendPaintingScope(/*target*/);
        }

        public static IDisposable SuspendPainting(this ISupportSuspendPainting target, LayoutSuspendTraversal layoutSuspendTraversal)
        {
            return new SuspendPaintingScope(/*target, layoutSuspendTraversal*/);
        }

        public static IDisposable SuspendPainting(this ISupportSuspendPainting target, Func<Control, bool> suspendLayoutContainerFilter)
        {
            return new SuspendPaintingScope(/*target, suspendLayoutContainerFilter*/);
        }
    }
    }
