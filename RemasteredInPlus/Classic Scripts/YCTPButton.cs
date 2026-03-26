using System;
using System.Collections.Generic;
using System.Text;

namespace RemasteredInPlus
{
    public class YCTPButton : StandardMenuButton
    {
        public YCTP ownerYCTP;
        public int number;
        public override void Press()
        {
            if (number == -2)
            {
                ownerYCTP.ClearSubmission();
                return;
            }
            else if (number == -3)
            {
                ownerYCTP.SubmitAnswer();
                return;
            }
            ownerYCTP.NumberEntered(number);
            base.Press();
        }
    }
}
