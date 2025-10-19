using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSem3PT1
{
    public interface IVector
    {
        int Dim { get; set; }


        void ChangeValueAtIndex(int index, double value);
        double GetValueAtIndex(int index);


        IVector Add(Vector secVec);
        IVector Minus(Vector secVec);
        IVector Multiply(double mult);
        double Multiply(Vector secVec);


        double Module();
        void ChangeDimensions(int dim);
    }
}
