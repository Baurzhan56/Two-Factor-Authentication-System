# Two-Factor-Authentication-System
A demonstration of two-factor authentication and event-driven programming in C#(educational console)

**Description**

This project is an educational example showcasing the implementation of the event model in C# through a user registration system with support for two-factor authentication and advertisement notifications.

**Key Features**

*Event-Driven Architecture:* Uses C# events to notify subscribers about new user registrations.

*Two-Factor Authentication:* Generates and sends verification codes upon registration.

*Extensibility:* Easy to add new event handlers (advertising, logging, notifications, etc.).

*Encapsulation:* Private fields, read-only properties, and clear separation of responsibilities between classes.

**System Components**

*CodeGenerator*

A static class that generates random verification codes in the range of 1000-9999.

*User*

A user model containing basic information:

*Name*

*Email*

*Password*

*UserRegisteredEventArgs*
A class inheriting from EventArgs used to pass additional event data (user email).

*UserManager*
The central managing class that:

Stores a list of registered users

Provides the UserRegistered event

Contains the Register() method to add users and trigger the event

**TwoFactorAuthentication**

The two-factor authentication module:

Subscribes to the registration event

Generates a verification code upon registration

Simulates sending the code to the user's email

Allows enabling/disabling verification via TurnOn()/TurnOff()

**Advertisement**

The advertising module:

Subscribes to the registration event

Sends promotional messages to new users

Provides flexible subscription management

**Technologies**

C# 7.0+

.NET (any compatible version)

.NET Event Model (EventHandler<TEventArgs>)
