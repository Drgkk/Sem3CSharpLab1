using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace NSem3PT1
{
    public class VectorList
    {
        class VectorNode
        {
            public int index;
            public double value;
            public VectorNode next;
            public VectorNode prev;

            public VectorNode(int index, double value)
            {
                this.index = index;
                this.value = value;
                this.next = null;
                this.prev = null;
            }

            public VectorNode(VectorNode vnCopy) : this(vnCopy.index, vnCopy.value)
            {

            }

            public override string ToString()
            {
                return "(" + index + ", " +  value + ")";
            }

            public override bool Equals(object obj)
            {
                if (obj == null || !(obj is VectorNode)) return false;
                VectorNode vN = (VectorNode)obj;
                if(index == vN.index && value == vN.value)
                    return true;
                else
                    return false;
            }

            public override int GetHashCode()
            {
                return ToString().GetHashCode();
            }
        }

        VectorNode first;
        private int size;

        public VectorList()
        {
            first = null;
            size = 0;
        }

        public VectorList(params double[] arr)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0.0)
                {
                    InsertLast(i, arr[i]);
                }
            }
        }

        public VectorList(VectorList vlCopy)
        {
            if (vlCopy == null || vlCopy.size == 0) return;
            InsertLast(vlCopy.first.index, vlCopy.first.value);
            VectorNode iter = vlCopy.first.next;
            while (!iter.Equals(vlCopy.first))
            {
                InsertLast(iter.index, iter.value);
                iter = iter.next;
            }
        }

        private void InsertLast(int index, double value)
        {
            VectorNode newNode = new VectorNode(index, value);
            if (first == null)
            {
                first = newNode;
                newNode.next = first;
                newNode.prev = first;
            }
            else if (first.next == first)
            {
                newNode.next = first.next;
                newNode.prev = first.prev;
                first.next = newNode;
                first.prev = newNode;
            }
            else
            {
                newNode.next = first;
                newNode.prev = first.prev;
                first.prev.next = newNode;
                first.prev = newNode;
            }
            size++;
        }

        public double GetValue(int coord)
        {
            if (size == 0) return 0.0;
            if (first.index == coord) return first.value;
            VectorNode iter = first.next;
            while (!iter.Equals(first))
            {
                if (iter.index == coord) return iter.value;
                iter = iter.next;
            }
            return 0.0;
        }

        public void SetValue(int coord, double value)
        {
            if (size == 0)
            {
                if (value == 0) return;
                VectorNode newNode = new VectorNode(coord, value);
                first = newNode;
                newNode.next = first;
                newNode.prev = first;
                size++;
            }
            else if (first.index == coord)
            {
                if(value != 0) first.value = value;
                else
                {
                    if (size == 1)
                    {
                        first = null;
                        size = 0;
                    }
                    else
                    {
                        first.next.prev = first.prev;
                        first.prev.next = first.next;
                        first = first.next;
                        size--;
                    }
                }
                return;
            }
            else if (coord > first.index && coord < first.next.index)
            {
                if (value == 0) return;
                VectorNode newNode = new VectorNode(coord, value);
                newNode.next = first.next;
                newNode.prev = first;
                first.next.prev = newNode;
                first.next = newNode;
                size++;
            }
            else
            {
                VectorNode iter = first.next;
                while (!iter.Equals(first))
                {
                    if (iter.index == coord)
                    {
                        if (value != 0) iter.value = value;
                        else
                        {
                            iter.next.prev = iter.prev;
                            iter.prev.next = iter.next;
                            size--;
                        }
                        return;
                    }

                    if (coord > iter.index && coord < iter.next.index)
                    {
                        if (value == 0) return;
                        VectorNode newNode = new VectorNode(coord, value);
                        newNode.next = iter.next;
                        newNode.prev = iter;
                        iter.next.prev = newNode;
                        iter.next = newNode;
                        size++;
                        return;
                    }
                    iter = iter.next;
                }

                if (value == 0) return;
                VectorNode newFirstNode = new VectorNode(coord, value);
                newFirstNode.prev = first.prev;
                newFirstNode.next = first;
                first.prev.next = newFirstNode;
                first.prev = newFirstNode;
                if (coord < first.index)
                    first = newFirstNode;
                size++;
            }
            
        }

        public override string ToString()
        {
            string text = "{";
            if (first != null)
            {
                text += first.ToString() + ", ";
                VectorNode iterNode = first.next;
                while (!iterNode.Equals(first))
                {
                    text += iterNode.ToString() + ", ";
                    iterNode = iterNode.next;
                }
            }
            

            text += "}";

            return text;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is VectorList)) return false;
            VectorList vL = (VectorList)obj;
            if(this.size != vL.size)
                return false;
            if (this.size == 0 && vL.size == 0) return true;
            if (!first.Equals(vL.first))
            {
                return false;
            }
            VectorNode thisListIter = first.next;
            VectorNode secondListIter = vL.first.next;
            while (!thisListIter.Equals(first))
            {
                if (!thisListIter.Equals(secondListIter))
                {
                    return false;
                }

                thisListIter = thisListIter.next;
                secondListIter = secondListIter.next;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
    }

    public class Vector : IVector
    {
        public VectorList values;
        public int Dim { get; set; }


        public Vector()
        {
            this.Dim = 0;
            this.values = new VectorList();
        }

        public Vector(int size)
        {
            if (size <= 0) throw new ArgumentOutOfRangeException();
            this.Dim = size;
            this.values = new VectorList();
        }

        public Vector(params double[] arr)
        {
            if (arr == null)
            {
                this.Dim = 0;
                this.values = new VectorList();
            }
            else
            {
                this.Dim = arr.Length;
                this.values = new VectorList(arr);
            }
        }

        public Vector(Vector vCopy)
        {
            if (vCopy == null) throw new ArgumentNullException();
            this.Dim = vCopy.Dim;
            this.values = new VectorList(vCopy.values);
        }

        public void ChangeValueAtIndex(int index, double value)
        {
            if (index >= Dim || index < 0) throw new IndexOutOfRangeException();
            values.SetValue(index, value);
        }

        public double GetValueAtIndex(int index)
        {
            if (index >= Dim || index < 0) throw new IndexOutOfRangeException();
            return values.GetValue(index);
        }

        public IVector Add(Vector secVec)
        {
            if (this.Dim != secVec.Dim) throw new Exception();
            Vector addVector = new Vector(this.Dim);
            for (int i = 0; i < Dim; i++)
            {
                addVector.ChangeValueAtIndex(i, this.GetValueAtIndex(i) + secVec.GetValueAtIndex(i));
            }

            return addVector;
        }

        public IVector Minus(Vector secVec)
        {
            if (this.Dim != secVec.Dim) throw new Exception();
            Vector minusVector = new Vector(this.Dim);
            for (int i = 0; i < Dim; i++)
            {
                minusVector.ChangeValueAtIndex(i, this.GetValueAtIndex(i) - secVec.GetValueAtIndex(i));
            }

            return minusVector;
        }

        public IVector Multiply(double mult)
        {
            Vector multiplyVector = new Vector(this.Dim);
            for (int i = 0; i < Dim; i++)
            {
                multiplyVector.ChangeValueAtIndex(i, this.GetValueAtIndex(i) * mult);
            }

            return multiplyVector;
        }

        public double Module()
        {
            if (Dim == 0) throw new Exception();
            double module = 0;
            for (int i = 0; i < Dim; i++)
            {
                module += Math.Pow(this.GetValueAtIndex(i), 2);
            }

            return Math.Sqrt(module);
        }

        public double Multiply(Vector secVec)
        {
            if (this.Dim != secVec.Dim) throw new Exception();
            double multiplyNumber = 0;
            for (int i = 0; i < Dim; i++)
            {
                multiplyNumber += this.GetValueAtIndex(i) * secVec.GetValueAtIndex(i);
            }

            return multiplyNumber;
        }

        public void ChangeDimensions(int dim)
        {
            if (dim <= 0) throw new ArgumentOutOfRangeException();
            if (dim < this.Dim)
            {
                for (int i = dim; i < this.Dim; i++)
                {
                    this.ChangeValueAtIndex(i, 0);
                }
            }
            this.Dim = dim;
        }

        public override string ToString()
        {
            return $"Vector(dim={Dim}, values={values.ToString()})";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Vector)) return false;
            Vector v = (Vector)obj;
            if (this.Dim != v.Dim) return false;
            if (this.values == null && v.values == null) return true;
            if (this.values == null || v.values == null) return false;
            return this.values.Equals(v.values);
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
