from abc import ABC, abstractmethod , abstractproperty 
from enum import Enum
#-------------------------------------------------Enum
class Color(Enum):
  BLACK = 1
  WHITE = 2
  GREY = 3
  BROWN = 4
  DARK_BROWN = 5
  BLACK_STRIPES = 6
  WHITE_STRIPES = 7

class Size(Enum):
  SMALL = 1
  MEDIUM = 2
  LARGE = 3
  HUGE = 4
  
  #//-------------------------------------------------abstract class
class Animal(ABC):
  #//-------------------------------------------------attribute/ contruc
  def __init__(self, color:Color , size:Size):
    self._color = color
    self._size = size
  #//-------------------------------------------------sound abstract
  @abstractmethod
  def sound(self):
    pass
  #//-------------------------------------------------eat abstract  
  @abstractmethod
  def eat(self):
    pass
  #//-------------------------------------------------abstract class และ extends
class Mammalia(Animal):
  #//-------------------------------------------------attribute /contructor
  def __init__(self, color:Color , size:Size ,numberBabie:int):
    super().__init__(color, size)
    self._numberBabie = numberBabie
  #//-------------------------------------------------run abstract
  @abstractmethod
  def run(self):
    pass

  #//-------------------------------------------------class extends
class Dog(Mammalia):
  #//-------------------------------------------------attribute /contructor (fierce:boolean)
  def __init__(self, color=Color.BROWN , size=Size.SMALL ,numberBabie:int=2, fierce:bool=False):
    super().__init__(color, size, numberBabie)
    self._fierce = fierce
  #//-------------------------------------------------bark
  def bark(self):
    return "yes"
  #//-------------------------------------------------bite
  def bite(self):
    return "yes"
  #//-------------------------------------------------sound Override
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat Override
  def eat(self):
    return "yes"
  #//-------------------------------------------------run Override
  def run(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ Dog ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"numberBabie: {self._numberBabie}  fierce: {self._fierce}")
    print(f"bark: {self.bark()}  bite: {self.bite()}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"run: {self.run()} ")
    
class ThaiRidgeBack(Dog):
  def __init__(self, color=Color.BROWN , size=Size.SMALL ,numberBabie:int=2, fierce:bool=False, origin:str="Thai"):
    super().__init__(color, size, numberBabie, fierce)
    self._origin = origin
  #//-------------------------------------------------bark
  def bark(self):
    return "yes"
  #//-------------------------------------------------bite
  def bite(self):
    return "yes"
  #//-------------------------------------------------sound Override
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat Override
  def eat(self):
    return "yes"
  #//-------------------------------------------------run Override
  def run(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ ThaiRidgeBack ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"numberBabie: {self._numberBabie}  fierce: {self._fierce}")
    print(f"bark: {self.bark()}  bite: {self.bite()}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"run: {self.run()} origin: {self._origin}")
    
class Aves(Animal):
  def __init__(self, color:Color , size:Size ):
    super().__init__(color, size)
    
  @abstractmethod
  def fly(self):
    pass

class Bird(Aves):
  def __init__(self, color=Color.WHITE , size=Size.SMALL ,egg:str="BirdEgg"):
    super().__init__(color, size)
    self._egg = egg
  def fly(self):
    return "pub pub"
  #//-------------------------------------------------sound Override
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat Override
  def eat(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ Bird ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"fly: {self.fly()} egg: {self._egg}")
    
class Hummingbird(Bird):
  def __init__(self, color=Color.WHITE , size=Size.SMALL ,egg:str="BirdEgg"):
    super().__init__(color, size, egg)
  def fly(self):
    return "pub pub"
  #//-------------------------------------------------sound Override
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat Override
  def eat(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ Hummingbird ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"fly: {self.fly()} egg: {self._egg}")
    
class Osteicthyes(Animal):
  def __init__(self, color:Color , size:Size,):
    super().__init__(color, size)
  @abstractmethod
  def swimming(self):
    pass
  
class Fish(Osteicthyes):
  def __init__(self, color=Color.WHITE , size=Size.SMALL ,waterGroup:str="FishGroup"):
    super().__init__(color, size)
    self._waterGroup = waterGroup
   #//-------------------------------------------------sound 
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat 
  def eat(self):
    return "yes"
  #//-------------------------------------------------swimming
  def swimming(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ Fish ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"swimming: {self.swimming()} waterGroup: {self._waterGroup}")
    
class AngleFish(Fish):
  def __init__(self, color=Color.WHITE , size=Size.SMALL ,waterGroup:str="FishGroup", location:str="Deep"):
    super().__init__(color, size, waterGroup)
    self._location = location
   #//-------------------------------------------------sound 
  def sound(self):
    return "yes"
  #//-------------------------------------------------eat 
  def eat(self):
    return "yes"
  #//-------------------------------------------------swimming
  def swimming(self):
    return "yes"
  #//-------------------------------------------------info()
  def info(self):
    print("============ AngleFish ===========")
    print(f"color: {self._color.name}  size: {self._size.name}")
    print(f"sound: {self.sound()}  eat: {self.eat()}")
    print(f"swimming: {self.swimming()} waterGroup: {self._waterGroup}")
    print(f"location: {self._location} ")
###################################################################  
d = Dog()
d.info()
t=ThaiRidgeBack()
t.info()
b = Bird()
b.info()
h = Hummingbird()
h.info()
f = Fish()
f.info()
a = AngleFish()
a.info()