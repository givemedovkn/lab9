internal class LineSegment
{
    private double _x;
    private double _y;

    public LineSegment()
    {
        _x = 0;
        _y = 1;
    }
    public LineSegment(double x, double y)
    {
        if (x <= y)
        {
            this._x = x;
            this._y = y;
        }
        else
        {
            this._x = y; 
            this._y = x;
        }
    }

    public static double operator !(LineSegment sec)
    {
        return sec._y - sec._x;
    }
    public static LineSegment operator ++(LineSegment sec)
    {
        return new LineSegment(sec._x - 1, sec._y + 1);
    }

    public static explicit operator double(LineSegment sec)
    {
        return (double)sec._y;
    }
    public static implicit operator int(LineSegment sec)
    {
        return (int)sec._x;
    }

    public static LineSegment operator -(LineSegment sec, int num)
    {
        return new LineSegment(sec._x - num, sec._y);
    }
    public static LineSegment operator -(int num, LineSegment sec)
    {
        return new LineSegment(sec._x, sec._y - num);
    }

    public static bool operator <(LineSegment sec1, LineSegment sec2)
    {
        if (sec1._x <= sec2._y && sec2._x <= sec1._y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public static bool operator >(LineSegment sec1, LineSegment sec2)
    {
        if (sec1._x <= sec2._y && sec2._x <= sec1._y)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public override string ToString()
    {
        return "[" + _x + "; " + _y + "]";
    }
}