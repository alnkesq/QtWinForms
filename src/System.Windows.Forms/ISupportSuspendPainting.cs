using System;
using System.Collections.Generic;
using System.Text;

namespace System.Windows.Forms
{
    public interface ISupportSuspendPainting
    {
        void BeginSuspendPainting();

        void EndSuspendPainting();
    }

}
