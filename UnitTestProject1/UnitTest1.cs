using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using NSem3PT1;

namespace UnitTestProject1
{
    [TestClass]
    public class VectorTest
    {
        /// <summary>
        /// To check if string is correctly empty when vector is empty
        /// </summary>
        [TestMethod]
        public void ToString_IsEmpty_CorrectlyDisplays()
        {
            //arrange
            Vector v = new Vector();
            //act
            string s = v.ToString();
            //assert
            Assert.AreEqual(s, "Vector(dim=0, values={})");
        }

        /// <summary>
        /// To check that the default constructor correctly sets default values
        /// </summary>
        [TestMethod]
        public void Constructor_Default_SetsEmpty()
        {
            //arrange
            //act
            Vector v = new Vector();
            //assert
            Assert.AreEqual(0, v.Dim);
            Assert.IsNotNull(v.values);
        }

        /// <summary>
        /// To check the dimension constructor, with correct value
        /// </summary>
        [TestMethod]
        public void Constructor_Size_SetsDimension()
        {
            //arrange
            int i = 5;
            //act
            Vector v = new Vector(i);
            //assert
            Assert.AreEqual(5, v.Dim);
            Assert.IsNotNull(v.values);
        }

        /// <summary>
        /// To check exception throw at incorrect dimension in dimension constructor
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Constructor_NegativeDimension_ThrowsArgumentOutOfRangeException()
        {
            //arrange
            int i = -1;
            //act
            //assert
            Vector v = new Vector(i);
        }

        /// <summary>
        /// The copy constructor correctly handles null copy
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_NullCopy_ThrowsArgumentNullException()
        {
            //arrange
            Vector nullVector = null;
            //act
            //assert
            Vector v = new Vector(nullVector);
        }

        /// <summary>
        /// Check that constructor from array correctly sets dimensions and values
        /// </summary>
        [TestMethod]
        public void Constructor_FromArray_SetsDimensionAndValues()
        {
            //arrange
            //act
            Vector v = new Vector(1, 0, 3.5);
            //assert
            Assert.AreEqual(3, v.Dim);
            string s = v.ToString();
            Assert.IsTrue(s.Contains("(0, 1)") || s.Contains("(0, 1.0)"));
            Assert.IsTrue(s.Contains("(2, 3,5)"));
        }

        /// <summary>
        /// Check, that copy constructor creates independent objects
        /// </summary>
        [TestMethod]
        public void CopyConstructor_CreatesEqualButDistinctObject()
        {
            //arrange
            Vector v1 = new Vector(2, 0, 5, 12, 0, 1);
            //act
            Vector v2 = new Vector(v1);
            //assert
            Assert.AreEqual(v1.Dim, v2.Dim);
            Assert.IsTrue(v1.Equals(v2));
            Assert.AreNotSame(v1, v2);
        }

        /// <summary>
        /// Check the format of ToString function
        /// </summary>
        [TestMethod]
        public void ToString_ContainsDimAndValues()
        {
            //arrange
            Vector v = new Vector(0, 2, 0, 4);
            //act
            string ts = v.ToString();
            //assert
            Assert.IsTrue(ts.Contains("dim=4"));
            Assert.IsTrue(ts.Contains("(1, 2)") || ts.Contains("(1, 2.0)"));
            Assert.IsTrue(ts.Contains("(3, 4)") || ts.Contains("(3, 4.0)"));
        }

        /// <summary>
        /// Checking Equals function on different dimensions
        /// </summary>
        [TestMethod]
        public void Equals_DifferentDimension_NotEqual()
        {
            //arrange
            Vector v1 = new Vector(1, 2);
            Vector v2 = new Vector(1, 2, 0);
            //act
            //assert
            Assert.IsFalse(v1.Equals(v2));
        }

        /// <summary>
        /// Check that Equals gives correct results with equal values
        /// </summary>
        [TestMethod]
        public void Equals_SameValues_Equal()
        {
            //arrange
            Vector v1 = new Vector(3, 0, 1);
            Vector v2 = new Vector(3, 0, 1);
            //act
            //assert
            Assert.IsTrue(v1.Equals(v2));
        }

        /// <summary>
        /// Check that getting value at empty list returns 0
        /// </summary>
        [TestMethod]
        public void GetValueAtIndex_EmptyList_GivesZeroBack()
        {
            //arrange
            Vector v = new Vector(5);
            //act
            double val = v.GetValueAtIndex(2);
            //assert
            Assert.AreEqual(0.0, val);
        }

        /// <summary>
        /// Check that ChangeValueAtIndex correctly adds value to an empty list
        /// </summary>
        [TestMethod]
        public void ChangeValueAtIndex_EmptyList_AddAndGetValue()
        {
            //arrange
            Vector v = new Vector(10);
            Vector compareVector = new Vector(0, 0, 7.5, 0, 0, 0, 0, 0, 0, 0);
            //act
            v.ChangeValueAtIndex(2, 7.5);
            //assert
            Assert.AreEqual(v, compareVector);
        }

        /// <summary>
        /// Check that changing value to zero correctly deletes a node, to keep the degenerate requirement
        /// </summary>
        [TestMethod]
        public void ChangeValueAtIndex_ValueZero_DeletesNode()
        {
            //arrange
            Vector v = new Vector(1, 0, 5, 6, 8, 0, 5, 0, 1, 5);
            Vector compareVector = new Vector(1, 0, 5, 6, 8, 0, 0, 0, 1, 5);
            //act
            v.ChangeValueAtIndex(6, 0);
            //assert
            Assert.AreEqual(v, compareVector);
        }

        /// <summary>
        /// Check correct adding of value at end of the array, to keep things sorted
        /// </summary>
        [TestMethod]
        public void ChangeValueAtIndex_AddValueAtTheEnd_CorrectlyAdds()
        {
            //arrange
            Vector v = new Vector(1, 0, 5, 6, 8, 0, 5, 0, 1, 0);
            Vector compareVector = new Vector(1, 0, 5, 6, 8, 0, 5, 0, 1, 5);
            //act
            v.ChangeValueAtIndex(9, 5);
            //assert
            Assert.AreEqual(v, compareVector);
        }

        /// <summary>
        /// Check correct adding between values, to keep things sorted
        /// </summary>
        [TestMethod]
        public void ChangeValueAtIndex_AddBetweenIndeces_CorrectlyAdded()
        {
            //arrange
            Vector v = new Vector(2, 5, 6, 7, 0, 0, 1, 2, 6);
            Vector compareVector = new Vector(2, 5, 6, 7, 2, 5, 1, 2, 6);
            //act
            v.ChangeValueAtIndex(5, 5);
            v.ChangeValueAtIndex(4, 2);
            //assert
            Assert.AreEqual(v, compareVector);
        }

        /// <summary>
        /// Check that value adds before head, if index is less, so the things are sorted
        /// </summary>
        [TestMethod]
        public void ChangeValueAtIndex_IndexLessThanHead_BecomesNewHead()
        {
            //arrange
            Vector v = new Vector(0, 0, 2, 4, 0, 12, 15, 17, 12);
            Vector compareVector = new Vector(2, 7, 2, 4, 0, 12, 15, 17, 12);
            //act
            v.ChangeValueAtIndex(1, 7);
            v.ChangeValueAtIndex(0, 2);
            //assert
            Assert.AreEqual(v, compareVector);
        }

        /// <summary>
        /// Checks exception throw, if index is bigger than vector's dimension
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(IndexOutOfRangeException))]
        public void ChangeValueAtIndex_IndexBiggerThanDimension_ThrowsIndexOutOfRangeException()
        {
            //arrange
            Vector v = new Vector(3);
            //act
            //assert
            v.ChangeValueAtIndex(5, 7);
        }

        /// <summary>
        /// Checks, that if index is bigger than dimension at GetValueAtIndex, throws exception
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(IndexOutOfRangeException))]
        public void GetValueAtIndex_IndexBiggerThanDimension_ThrowsIndexOutOfRangeException()
        {
            //arrange
            Vector v = new Vector(3);
            //act
            //assert
            v.GetValueAtIndex(5);
        }

        /// <summary>
        /// Checking throwing exception when adding two incompatible vectors
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Add_TwoVectorsIncompatible_ThrowsException()
        {
            //arrange
            Vector v1 = new Vector(1, 2, 0);
            Vector v2 = new Vector(0, -2, 3, 5);
            //act
            //assert
            v1.Add(v2);
        }

        /// <summary>
        /// Checking correct adding of two vectors
        /// </summary>
        [TestMethod]
        public void Add_TwoVectors_ReturnsSum()
        {
            //arrange
            Vector v1 = new Vector(1, 2, 0, 2.3, 4.5);
            Vector v2 = new Vector(0, -2, 3, 5.2, 3.5);
            Vector expected = new Vector(1, 0, 3, 7.5, 8);
            //act
            IVector result = v1.Add(v2);
            //assert
            Assert.AreEqual(result, expected);
        }

        /// <summary>
        /// Checking throwing exception when difference two incompatible vectors
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Minus_TwoVectorsIncompatible_ThrowsException()
        {
            //arrange
            Vector v1 = new Vector(1, 2, 0);
            Vector v2 = new Vector(0, -2, 3, 5);
            //act
            //assert
            v1.Minus(v2);
        }

        /// <summary>
        /// Checking correct difference of two vectors
        /// </summary>
        [TestMethod]
        public void Minus_TwoVectors_ReturnsDifference()
        {
            //arrange
            Vector v1 = new Vector(1, 2, 0, 5.2, 4.5);
            Vector v2 = new Vector(0, -2, 3, 5.2, 3.5);
            Vector expected = new Vector(1, 4, -3, 0, 1);
            //act
            IVector result = v1.Minus(v2);
            //assert
            Assert.AreEqual(result, expected);
        }

        /// <summary>
        /// Check that a vector is correctly scaled by a scalar
        /// </summary>
        [TestMethod]
        public void Multiply_ByScalar_ScalesAllCoordinates()
        {
            //arrange
            Vector v = new Vector(1, 2, 0, 5.2, 4.5);
            double mult = 2.5;
            Vector expected = new Vector(2.5, 5, 0, 13, 11.25);
            //act
            IVector result = v.Multiply(mult);
            //assert
            Assert.AreEqual(result, expected);
        }

        /// <summary>
        /// Check that module gives exception when zero dimensions
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Module_ZeroDimensions_ThrowsException()
        {
            //arrange
            Vector v = new Vector();
            //act
            //assert
            double mod = v.Module();
        }

        /// <summary>
        /// Check correctness of module function
        /// </summary>
        [TestMethod]
        public void Module_ReturnsEuclideanNorm()
        {
            //arrange
            Vector v = new Vector(3, 4);
            //act
            double mod = v.Module();
            //assert
            Assert.AreEqual(5.0, mod, 1e-9);

        }

        /// <summary>
        /// Check correctness of vector dot product
        /// </summary>
        [TestMethod]
        public void Multiply_VectorDotProduct_ReturnsScalar()
        {
            //arrange
            Vector v1 = new Vector(1, 2, 3);
            Vector v2 = new Vector(4, 0, -1);
            //act
            double dot = v1.Multiply(v2);
            //assert
            Assert.AreEqual(1.0, dot, 1e-9);
        }

        /// <summary>
        /// Check correctness of dimensionChange when changing to bigger dimension
        /// </summary>
        [TestMethod]
        public void ChangeDimensions_ResizeVectorToBigger_AdjustsDimension()
        {
            //arrange
            Vector v = new Vector(1, 2, 3);
            Vector expected = new Vector(1, 2, 3, 0, 0);
            //act
            v.ChangeDimensions(5);
            //assert
            Assert.AreEqual(v, expected);
        }

        /// <summary>
        /// Check that when changing to lesser dimension, it keeps the degenerate property
        /// </summary>
        [TestMethod]
        public void ChangeDimensions_ResizeVectorToLesser_AdjustsDimensionDeleteExcess()
        {
            //arrange
            Vector v = new Vector(1, 2, 3, 5, 0, 8, 9, 3);
            Vector expected = new Vector(1, 2);
            //act
            v.ChangeDimensions(2);
            //assert
            Assert.AreEqual(v, expected);
        }

        /// <summary>
        /// Check that incorrect dimensions are not accepted
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ChangeDimensions_ResizeVectorToLessThanZero_ThrowException()
        {
            //arrange
            Vector v = new Vector(1, 2, 3, 5, 0, 8, 9, 3);
            //act
            //assert
            v.ChangeDimensions(-3);
        }
    }

    [TestClass]
    public class VectorListTest
    {
        /// <summary>
        /// Check that default constructor correctly does empty list
        /// </summary>
        [TestMethod]
        public void DefaultConstructor_CreatesEmptyList()
        {
            //arrange
            //act
            VectorList vl = new VectorList();
            //assert
            Assert.AreEqual("{}", vl.ToString());
            Assert.IsFalse(vl.Equals(null));
        }

        /// <summary>
        /// Check that params constructor with empty array creates empty list
        /// </summary>
        [TestMethod]
        public void ParamsConstructor_NullArray_CreatesEmptyList()
        {
            //arrange
            //act
            VectorList vl = new VectorList((double[])null);
            //assert
            Assert.AreEqual("{}", vl.ToString());
        }

        /// <summary>
        /// Check that params constructor with all zeroes keeps degenerate property
        /// </summary>
        [TestMethod]
        public void ParamsConstructor_AllZeros_CreatesEmptyList()
        {
            //arrange
            //act
            VectorList vl = new VectorList(0.0, 0.0, 0.0);
            //assert
            Assert.AreEqual("{}", vl.ToString());
        }

        /// <summary>
        /// Check that params constructor with zeroes keeps degenerate property
        /// </summary>
        [TestMethod]
        public void ParamsConstructor_NonZeroValues_InsertsCorrectly()
        {
            //arrange
            //act
            VectorList vl = new VectorList(0.0, 2.5, 0.0, -1.0);
            string s = vl.ToString();
            //assert
            Assert.IsTrue(s.Contains("(1, 2,5)"));
            Assert.IsTrue(s.Contains("(3, -1)"));
        }

        /// <summary>
        /// Check correctness of handling copying of empty list
        /// </summary>
        [TestMethod]
        public void CopyConstructor_NullOrEmpty_CopyIsEmpty()
        {
            //arrange
            VectorList a = null;
            VectorList empty = new VectorList();
            //act
            VectorList copyFromNull = new VectorList(a);
            VectorList copyFromEmpty = new VectorList(empty);
            //assert
            Assert.AreEqual("{}", copyFromNull.ToString());
            Assert.AreEqual("{}", copyFromEmpty.ToString());
        }

        /// <summary>
        /// Check that copy constructor creates distinct objects
        /// </summary>
        [TestMethod]
        public void CopyConstructor_DeepCopy_ModifyingOriginalDoesNotAffectCopy()
        {
            //arrange
            VectorList original = new VectorList(1.0, 0.0, 3.0);
            //act
            original.SetValue(5, 7.5);

            VectorList copy = new VectorList(original);

            original.SetValue(2, 0.0);
            original.SetValue(1, 9.9); 
            //assert
            Assert.IsTrue(copy.GetValue(2) == 3.0);
            Assert.IsTrue(copy.GetValue(5) == 7.5);
            Assert.IsTrue(copy.GetValue(1) == 0.0);
            Assert.IsTrue(original.GetValue(1) == 9.9);
        }

        /// <summary>
        /// Check that GetValue on empty list returns zero
        /// </summary>
        [TestMethod]
        public void GetValue_OnEmptyList_ReturnsZero()
        {
            //arrange
            //act
            VectorList vl = new VectorList();
            //assert
            Assert.AreEqual(0.0, vl.GetValue(10));
        }

        /// <summary>
        /// Check that GetValue returns correct value at existing coordinate
        /// </summary>
        [TestMethod]
        public void GetValue_ExistingCoordinate_ReturnsValue()
        {
            //arrange
            VectorList vl = new VectorList();
            vl.SetValue(3, 4.25);
            //act
            double value = vl.GetValue(3);
            //assert
            Assert.AreEqual(4.25, value);
        }

        /// <summary>
        /// Check that GetValue returns zero at non including coordinate
        /// </summary>
        [TestMethod]
        public void GetValue_NonExistingCoordinate_ReturnsZero()
        {
            //arrange
            VectorList vl = new VectorList(0.0, 5.0);
            //act
            double value = vl.GetValue(10);
            //assert
            Assert.AreEqual(0.0, value);
        }

        /// <summary>
        /// Check that setting new value in the middle keeps the sorted order
        /// </summary>
        [TestMethod]
        public void SetValue_AddNewNodeInMiddle_InsertsCorrectly()
        {
            //arrange
            VectorList vl = new VectorList();
            //act
            vl.SetValue(1, 1.0);
            vl.SetValue(5, 5.0);
            vl.SetValue(3, 3.0);
            //assert
            string s = vl.ToString();
            Assert.IsTrue(s.Contains("(1, 1), (3, 3), (5, 5)"));
        }

        /// <summary>
        /// Check that setting value with index less than first index puts first on that element, to keep things sorted
        /// </summary>
        [TestMethod]
        public void SetValue_AddNewNodeBeforeFirst_MakesNewFirst()
        {
            //arrange
            VectorList vl = new VectorList();
            //act
            vl.SetValue(2, 2.0);
            vl.SetValue(5, 5.0);
            vl.SetValue(1, 1.0);
            //assert
            string s = vl.ToString();
            Assert.IsTrue(s.StartsWith("{(1, 1)"));
        }

        /// <summary>
        /// Check that SetValue correctly updates existing value
        /// </summary>
        [TestMethod]
        public void SetValue_UpdateExisting_ChangesValue()
        {
            //arrange
            VectorList vl = new VectorList();
            //act
            vl.SetValue(4, 4.5);
            //assert
            Assert.AreEqual(4.5, vl.GetValue(4));
        }

        /// <summary>
        /// Check that when setting zero with setvalue removes single element
        /// </summary>
        [TestMethod]
        public void SetValue_SetZero_RemovesSingleElement()
        {
            //arrange
            VectorList vl = new VectorList();
            //act
            vl.SetValue(7, 7.0);
            vl.SetValue(7, 0.0);
            //assert
            Assert.AreEqual("{}", vl.ToString());
            Assert.AreEqual(0.0, vl.GetValue(7));
        }

        /// <summary>
        /// Check that setting zero on nothing changes nothing, keeping degenerate property
        /// </summary>
        [TestMethod]
        public void SetValue_SetZeroOnNonExisting_DoesNothing()
        {
            //arrange
            VectorList vl = new VectorList(1.0);
            //act
            string before = vl.ToString();
            vl.SetValue(5, 0.0);
            //assert
            Assert.AreEqual(before, vl.ToString());
        }

        /// <summary>
        /// Format checks for empty and non empty objects ToString
        /// </summary>
        [TestMethod]
        public void ToString_EmptyAndNonEmpty_FormatChecks()
        {
            //arrange
            VectorList empty = new VectorList();
            //act
            VectorList vl = new VectorList();
            vl.SetValue(0, 1.0);
            vl.SetValue(2, 2.0);
            string s = vl.ToString();
            //assert
            Assert.IsTrue(s.StartsWith("{"));
            Assert.IsTrue(s.EndsWith("}"));
            Assert.IsTrue(s.Contains("(0, 1)"));
            Assert.IsTrue(s.Contains("(2, 2)"));
        }

        /// <summary>
        /// Check that objects are equal constructed differenty
        /// </summary>
        [TestMethod]
        public void Equals_SameContentDifferentConstruction_ReturnsTrue()
        {
            //arrange
            VectorList a = new VectorList(0.0, 2.0, 0.0, 4.0);
            VectorList b = new VectorList();
            //act
            b.SetValue(1, 2.0);
            b.SetValue(3, 4.0);
            //assert
            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(b.Equals(a));
        }

        /// <summary>
        /// Check Equals function returning false when dimensions are differemt, it is compared to null or different type
        /// </summary>
        [TestMethod]
        public void Equals_DifferentContentOrSize_ReturnsFalse()
        {
            //arrange
            VectorList a = new VectorList(1.0);
            VectorList b = new VectorList(1.0, 2.0);
            //act
            //assert
            Assert.IsFalse(a.Equals(b));
            Assert.IsFalse(a.Equals(null));
            Assert.IsFalse(a.Equals("not a vector"));
        }


    }
}
