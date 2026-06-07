# C# Object-Oriented Programming Questions and Answers

## 1. What is the difference between a class and an object? Give one real-life example of each.
**Answer:**  
A class is a blueprint used to define the properties and behaviours that objects created from it will have. An object is a real instance of a class.

**Example:**  
A `Car` is a class, while a specific blue Toyota is an object created from that class.

---

## 2. What does the `new` keyword do when you create an object in C#?
**Answer:**  
The `new` keyword creates a new object from a class, allocates memory for it, and calls its constructor.

---

## 3. Explain what a constructor is. When does it run, and why is it useful?
**Answer:**  
A constructor is a special member of a class that is used to initialize an object. It runs automatically when a new object is created. It is useful because it allows required values to be assigned and validated when the object is created.

---

## 4. What is the purpose of the `private` access modifier? Why should fields usually be private?
**Answer:**  
The `private` access modifier makes a member accessible only inside the class where it is declared. Fields should usually be private so that their values cannot be changed directly from outside the class. This protects the internal state of the object and supports encapsulation.

---

## 5. What is the difference between a full property with a backing field and an auto property? When would you use each?
**Answer:**  
A full property uses a private backing field and allows custom logic such as validation when a value is read or assigned. An auto property is shorter and allows C# to manage the backing field automatically.

Use a full property when validation or other logic is required. Use an auto property when no special logic is needed.

---

## 6. Explain the IS-A relationship. Give one correct example and one incorrect example of inheritance.
**Answer:**  
An IS-A relationship means that one class is a more specific type of another class.

**Correct example:**  
A `SavingsAccount` is a `BankAccount`.

**Incorrect example:**  
A `BankAccount` is not a `Customer`. A customer may have a bank account, but a bank account is not a type of customer.

---

## 7. What does the `virtual` keyword do on a method? What does `override` do in a child class?
**Answer:**  
The `virtual` keyword allows a method in a parent class to be replaced by a child class. The `override` keyword is used in the child class to provide a different implementation of that method.

---

## 8. What is the difference between an abstract class and an interface? Give one situation where you would choose each.
**Answer:**  
An abstract class is a base class that can contain shared data, constructors, implemented methods, and abstract methods. An interface defines a contract that classes must follow.

Use an abstract class when related classes need shared state or common behaviour. Use an interface when different classes need to support the same capability.

**Example:**  
Use an abstract class for different payment types that share common payment details. Use an interface for classes that must support printing or exporting.

---

## 9. A class can implement multiple interfaces but can only inherit from one class. Why is this important?
**Answer:**  
This prevents confusion and conflicts that can happen when a class inherits behaviour and state from multiple parent classes. At the same time, multiple interfaces allow a class to support several capabilities without creating inheritance conflicts.

This makes the design easier to understand, reduces ambiguity, and encourages the use of composition and clear contracts.
