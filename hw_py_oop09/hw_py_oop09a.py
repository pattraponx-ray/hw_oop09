import math
from abc import ABC , abstractmethod , abstractproperty
  #//-------------------------------------------------abstract class
class Shape(ABC):
  #//-------------------------------------------------attribute (radius)
  def __init__(self, name:str="Shape"):
    self._name = name
  #//-------------------------------------------------abstractmethod area  
  @abstractmethod
  def area(self):
    pass
  #//-------------------------------------------------abstractmethod printinfo
  @abstractmethod
  def printinfo(self):
    pass
  
  #//-------------------------------------------------Circle extends Shape
class Circle(Shape):
  #//-------------------------------------------------attribute (radius) / contructor
  def __init__(self, name:str="Circle", radius:float=10):
    super().__init__(name)
    self._radius = radius
  #//-------------------------------------------------over area
  def area(self):
    return math.pi * (self._radius *self._radius)
  #//-------------------------------------------------over printinfo
  def printinfo(self):
    print(f"============= {self._name} ===========")
    print(f"Radius: {self._radius} | PI: {math.pi:.2f}")
    print(f"Area: {self.area():.2f}") ## ทศนิยม 2ตำแหน่ง
  #//-------------------------------------------------Cylinder(Circle)  
class Cylinder(Circle):
  #//-------------------------------------------------attribute
  def __init__(self, name:str="Cylinder", radius:float=10 , length:float=10):
    super().__init__(name , radius)
    self._length = length
  #//-------------------------------------------------over area
  def area(self):
    return 2 * math.pi * self._radius * (self._radius + self._length)
  #//-------------------------------------------------volume
  def volume(self):
    return math.pi * (self._radius * self._radius) * self._length
  #//-------------------------------------------------over printinfo
  def printinfo(self):
    print(f"============= {self._name} ===========")
    print(f"Radius: {self._radius}    | Length: {self._length} | PI: {math.pi:.2f}")
    print(f"Area: {self.area():.2f} | Volume: {self.volume():.2f}") ## ทศนิยม 2ตำแหน่ง  
    
  #//-------------------------------------------------Rectangle(Shape)
class Rectangle(Shape):
  #//-------------------------------------------------attribute (radius) / contructor
  def __init__(self, name:str="Rectangle", width:float=10 , height:float=10):
    super().__init__(name)
    self._width = width
    self._height = height
  #//-------------------------------------------------over area
  def area(self):
    return self._height *self._width
  #//-------------------------------------------------over printinfo
  def printinfo(self):
    print(f"============= {self._name} ===========")
    print(f"width: {self._width} | height: {self._height} ")
    print(f"Area: {self.area():.2f}") ## ทศนิยม 2ตำแหน่ง
  
class Polygon(Rectangle):
  #//-------------------------------------------------attribute
  def __init__(self, name:str="Polygon", width:float=10 , height:float=10 , n:int=6):
    super().__init__(name , width , height)
    self._n = n
  #//-------------------------------------------------over area
  def area(self):
    return (0.5 * self._width * self._height) *self._n
  #//-------------------------------------------------volume
  def volume(self):
    return self.area() * self._n
  #//-------------------------------------------------over printinfo
  def printinfo(self):
    print(f"============= {self._name} ===========")
    print(f"width: {self._width}    | height: {self._height}  | N: {self._n}")
    print(f"Area: {self.area():.2f} | Volume: {self.volume():.2f}") ## ทศนิยม 2ตำแหน่ง  
    
    
    
#################################
c = Circle()
c.printinfo()

cy = Cylinder()
cy.printinfo()

r = Rectangle()
r.printinfo()

p = Polygon()
p.printinfo()
