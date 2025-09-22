import math

nota = 0
raiz_c = 0.0
potencia = 0.0

try:
    print("Ingresar nota: ")
    nota = int(input())

    if 0 <= nota <= 20:
        match nota:
            case n if 0 <= n <= 10:
                print("DESAPROBADO")
            case n if 11 <= n <= 13:
                print("REGULAR")
            case n if 14 <= n <= 17:
                print("BUENO")
            case n if 18 <= n <= 20:
                print("EXCELENTE")

        if nota >= 14 and nota % 2 == 0:
            print("Buen desempeño con nota par")
        elif nota % 2 != 0 or nota < 11:
            print("Necesita reforzar.")
    else:
        print("Hubo un error, la nota debe estar entre 0 y 20")
    
    raiz_c = math.sqrt(nota)
    potencia = math.pow(nota, 3)

    print("La nota es:", nota)
    print("La raíz cuadrada es:", raiz_c)
    print("La potencia al cubo es:", potencia)

except ValueError:
    print("Tiene que ingresar un número")
