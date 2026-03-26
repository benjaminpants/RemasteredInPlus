using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus
{
    public class ClassicBaldi : Baldi
    {
        protected override void VirtualUpdate()
        {
            base.VirtualUpdate();
            if (extraAnger > 0f)
            {
                GetAngry(0f);
                extraAnger -= Time.deltaTime * extraAngerDrain;
                if (extraAnger < 0f)
                {
                    extraAnger = 0f;
                }
            }
        }
    }
}
