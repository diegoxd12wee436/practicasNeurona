using System;
using System.Collections.Generic;
using System.Text;

namespace practicasNeurona.MNIST.Data
{
    public class MnistImage
    {
        public byte[] Pixels { get; set; }
        public byte Label { get; set; }


        public MnistImage(byte[] pixels, byte label)
        {
            Pixels = pixels;
            Label = label;
        }
    }
}
