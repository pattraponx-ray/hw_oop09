#include <iostream>
#include <cmath>
using namespace std;

class Shape{
  protected:
    string name;
  public:
    Shape(string name): name(name){}
    Shape():Shape("Shape"){}
    virtual double area() = 0 ;
    virtual void printinfo() = 0 ;
};
  //-------------------------------------------------Rectangle extends Shape
class Circle :public Shape{
  //-------------------------------------------------attribute
  protected:
    double radius;
  //-------------------------------------------------contructor
  public:
    Circle(string name, double radius):Shape(name), radius(radius){}
    Circle():Circle("Circle", 10){}
  //-------------------------------------------------over area
  double area() override {return M_PI * (radius * radius);}
  //-------------------------------------------------over printinfo
  void printinfo() override {
    cout << "============= " << name << " =============" <<endl;
    cout << "Radius: " << radius << endl;
    cout << "Area: " << area() << endl;
  }
};

  //-------------------------------------------------Cylinder extends Circle
class Cylinder: public Circle{
  //-------------------------------------------------attribute
  protected:
    double length;
  //-------------------------------------------------contructor
  public:
    Cylinder(string name, double radius, double length):Circle(name, radius), length(length){}
    Cylinder():Cylinder("Cylinder" , 10 ,10){}
  //-------------------------------------------------over area
  double area() override {return 2 * M_PI * radius * (radius + length);}
  //-------------------------------------------------volume
  double volume(){return M_PI * (radius * radius) * length;}
  //-------------------------------------------------over printinfo
  void printinfo() override {
    cout << "============= " << name << " =============" <<endl;
    cout << "Radius: " << radius <<"    | Length: " << length <<endl;
    cout << "Area: " << area() <<" | Volume: " << volume() <<endl;
  }
};

//-------------------------------------------------Rectangle extends Shape
class Rectangle: public Shape{
  //-------------------------------------------------attribute
  protected:
    double width;
    double height;
  //-------------------------------------------------contructor
  public:
  Rectangle(string name ,double width ,double height): Shape(name), width(width), height(height){}
  Rectangle():Rectangle("Rectangle", 10, 10){}
  //-------------------------------------------------over area
  double area() override {return width * height;}
  //-------------------------------------------------over printinfo
  void printinfo() override {
    cout << "============= " << name << " =============" <<endl;
    cout << "width: " << width <<" | height: " << height <<endl;
    cout << "Area: " << area() << endl;
  }
};

  //-------------------------------------------------Polygon extends Rectangle
class Polygon: public Rectangle{
  //-------------------------------------------------attribute
  protected:
    int n;
  //-------------------------------------------------contructor
  public:
    Polygon(string name ,double width ,double height ,int n):Rectangle(name ,width, height), n(n){}
    Polygon():Polygon("Polygon", 10 , 10 ,7){}
  //-------------------------------------------------over area
  double area() override {return( 0.5 * width * height) * n;}
  //-------------------------------------------------volume
  double volume() {return area() * height;}
  //-------------------------------------------------over printinfo
  void printinfo() override {
    cout << "============= " << name << " =============" <<endl;
    cout << "width: " << width <<"  | height: " << height << " | N: " << n <<endl;
    cout << "Area:  " << area() <<" | Volume: "<< volume() <<endl;
  }
};


int main() 
{
    Circle c;
    c.printinfo();
    Cylinder cy;
    cy.printinfo();
    Rectangle r;
    r.printinfo();
    Polygon p;
    p.printinfo();
    return 0;
}