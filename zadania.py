def liczba(pytanie):
    return float(input(pytanie).replace(",", "."))


def kalkulator():
    a = liczba("Pierwsza liczba: ")
    b = liczba("Druga liczba: ")
    znak = input("Działanie (+, -, *, /): ").strip()
    if znak == "+":
        wynik = a + b
    elif znak == "-":
        wynik = a - b
    elif znak == "*":
        wynik = a * b
    elif znak == "/" and b != 0:
        wynik = a / b
    elif znak == "/":
        print("Nie można dzielić przez zero.")
        return
    else:
        print("Nieznane działanie.")
        return
    print(f"Wynik: {wynik:g}")


def temperatura():
    skala = input("Skala wejściowa (C/F): ").strip().upper()
    t = liczba("Temperatura: ")
    if skala == "C":
        print(f"{t:g} °C = {t * 1.8 + 32:g} °F")
    elif skala == "F":
        print(f"{t:g} °F = {(t - 32) / 1.8:g} °C")
    else:
        print("Wybierz C lub F.")


def oceny():
    ile = int(input("Ile ocen? "))
    if ile < 1:
        print("Podaj co najmniej jedną ocenę.")
        return
    suma = 0
    for i in range(ile):
        ocena = int(input(f"Ocena {i + 1}: "))
        if not 1 <= ocena <= 6:
            print("Ocena musi być od 1 do 6.")
            return
        suma += ocena
    srednia = suma / ile
    print(f"Średnia: {srednia:.2f}")
    print("Uczeń zdał." if srednia >= 3 else "Uczeń nie zdał.")


if __name__ == "__main__":
    wybor = input("1. Kalkulator\n2. Temperatura\n3. Średnia ocen\nWybór: ")
    try:
        if wybor == "1":
            kalkulator()
        elif wybor == "2":
            temperatura()
        elif wybor == "3":
            oceny()
        else:
            print("Wybierz numer od 1 do 3.")
    except ValueError:
        print("Podaj poprawną liczbę.")
