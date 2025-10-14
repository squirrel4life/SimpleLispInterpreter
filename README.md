# SimpleLispInterpreter

## 🇵🇱 Opis projektu
**SimpleLispInterpreter** to prosty interpreter języka **Lisp**, napisany w **C#**.
Projekt powstał w celu zrozumienia mechanizmów działania języków funkcyjnych oraz sposobu interpretacji wyrażeń S–wyrażeń (S-expressions).
Implementacja obejmuje parser, ewaluator i podstawowe funkcje wbudowane.

Projekt ma charakter edukacyjny – stanowi świetną bazę do nauki zasad działania języków interpretowanych, rekurencji i parsowania wyrażeń.

## 🇵🇱 Funkcjonalności
- Parsowanie wyrażeń Lispowych (S-expressions)
- Ewaluacja wyrażeń arytmetycznych i logicznych
- Obsługa funkcji zagnieżdżonych i rekurencyjnych
- Możliwość rozszerzania o własne funkcje użytkownika
- Prosty REPL (Read–Eval–Print Loop)

## 🇵🇱 Technologie
- C# / .NET 6
- Programowanie funkcyjne
- Rekurencja, drzewo składniowe (AST)
- Wzorzec Interpreter

## 🇵🇱 Uruchomienie
1. Sklonuj repozytorium:
```bash
git clone https://github.com/squirrel4life/SimpleLispInterpreter.git
cd SimpleLispInterpreter  
```
2. Uruchom aplikację:
```
dotnet run
```   

## 🇵🇱 Przykład
```lisp
Hello, World!
This is your Lisp interpreter. Please type your command here.
If you wanna exit, please enter "quit".
(+ 3 4)
7
(define x 5)
The variable x has been assigned a value of 5.
(* x 16)
80
(define (squarediff x y) (- (* x x) (* y y)))
The function squarediff has been successfully registered.
(define y (squarediff 5 4))
The variable y has been assigned a value of 9.
(if (> y x) 42 0)
42
```

<br/>
<br/>

# 🇬🇧 Project description
**SimpleLispInterpreter** is a minimal **Lisp interpreter** written in **C#**.
The project was created to understand the internal mechanisms of functional programming languages and how S–expressions are interpreted.
It includes a parser, evaluator, and a set of basic built-in functions.

This is an educational project, serving as a great base for learning recursion, expression parsing, and interpreter design.

## 🇬🇧 Features
- Parses Lisp expressions (S-expressions)
- Evaluates arithmetic and logical operations
- Supports nested and recursive functions
- Easily extendable with user-defined functions
- Simple REPL (Read–Eval–Print Loop)

## 🇬🇧 Tech stack
- C# / .NET 6
- Functional programming concepts
- Recursion, Abstract Syntax Tree (AST)
- Interpreter design pattern

## 🇬🇧 How to run
1. Sklonuj repozytorium:
```bash
git clone https://github.com/squirrel4life/SimpleLispInterpreter.git
cd SimpleLispInterpreter  
```
2. Uruchom aplikację:
```
dotnet run
```

## 🇬🇧 Example
```lisp
Hello, World!
This is your Lisp interpreter. Please type your command here.
If you wanna exit, please enter "quit".
(+ 3 4)
7
(define x 5)
The variable x has been assigned a value of 5.
(* x 16)
80
(define (squarediff x y) (- (* x x) (* y y)))
The function squarediff has been successfully registered.
(define y (squarediff 5 4))
The variable y has been assigned a value of 9.
(if (> y x) 42 0)
42
```
