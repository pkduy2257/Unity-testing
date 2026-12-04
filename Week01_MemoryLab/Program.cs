using Week01_MemoryLab;

BoxingLab.Run();
var p1 = new PointStruct { X = 10, Y = 20 };
var p2 = p1;
p2.X = 999;

var c1 = new PointClass { X = 10, Y = 20 };
var c2 = c1;
c2.X = 999;

int number = 5;
DoubleByValue(number);
DoubleByRef(ref number);

static void DoubleByValue(int x) => x *= 2;
static void DoubleByRef(ref int x) => x *= 2;

struct PointStruct { public int X; public int Y; }
class PointClass { public int X; public int Y; }