using System.Drawing;
using Poltergeist.Automations.Structures.Shapes;
using Poltergeist.Operations.Inputting;

namespace Poltergeist.Android.HybridEmulators;

// todo: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/unions
public static partial class HybridOperatorExtensions
{
    extension(IHybridOperator @operator)
    {
        public IHybridOperator Tap(Rectangle targetRectangle, HybridInputOptions? options = null)
        {
            @operator.Hand.Tap(new ShapePosition(targetRectangle), options);
            return @operator;
        }

        public IHybridOperator Tap(IShape targetShape, HybridInputOptions? options = null)
        {
            @operator.Hand.Tap(new ShapePosition(targetShape), options);
            return @operator;
        }

        public IHybridOperator Tap(Point targetPoint, HybridInputOptions? options = null)
        {
            @operator.Hand.Tap(new CoarsePoint(targetPoint), options);
            return @operator;
        }

        public IHybridOperator Tap(string key, HybridInputOptions? options = null)
        {
            @operator.Hand.Tap(new NamedPosition(key), options);
            return @operator;
        }

        public IHybridOperator Tap(HybridInputOptions? options = null)
        {
            @operator.Hand.Tap(new LastPoint(), options);
            return @operator;
        }


        public IHybridOperator LongTap(Rectangle targetRectangle, HybridInputOptions? options = null)
        {
            @operator.Hand.LongTap(new ShapePosition(targetRectangle), options);
            return @operator;
        }

        public IHybridOperator LongTap(IShape targetShape, HybridInputOptions? options = null)
        {
            @operator.Hand.LongTap(new ShapePosition(targetShape), options);
            return @operator;
        }

        public IHybridOperator LongTap(Point targetPoint, HybridInputOptions? options = null)
        {
            @operator.Hand.LongTap(new CoarsePoint(targetPoint), options);
            return @operator;
        }

        public IHybridOperator LongTap(string key, HybridInputOptions? options = null)
        {
            @operator.Hand.LongTap(new NamedPosition(key), options);
            return @operator;
        }

        public IHybridOperator LongTap(HybridInputOptions? options = null)
        {
            @operator.Hand.LongTap(new LastPoint(), options);
            return @operator;
        }


        public IHybridOperator Swipe(Rectangle beginRectangle, Rectangle endRectangle, HybridInputOptions? options = null)
        {
            @operator.Hand.Swipe(new ShapePosition(beginRectangle), new ShapePosition(endRectangle), options);
            return @operator;
        }

        public IHybridOperator Swipe(IShape beginShape, IShape endShape, HybridInputOptions? options = null)
        {
            @operator.Hand.Swipe(new ShapePosition(beginShape), new ShapePosition(endShape), options);
            return @operator;
        }

        public IHybridOperator Swipe(Point beginPoint, Point endPoint, HybridInputOptions? options = null)
        {
            @operator.Hand.Swipe(new CoarsePoint(beginPoint), new CoarsePoint(endPoint), options);
            return @operator;
        }

        public IHybridOperator Swipe(string beginKey, string endKey, HybridInputOptions? options = null)
        {
            @operator.Hand.Swipe(new NamedPosition(beginKey), new NamedPosition(endKey), options);
            return @operator;
        }
    }
}