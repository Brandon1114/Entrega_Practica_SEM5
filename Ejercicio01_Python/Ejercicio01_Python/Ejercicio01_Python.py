try:
    print("Ingresar precio unitario del producto: ")
    precio_producto = float(input())

    print("Ingresar su tipo de usuario:")
    print("[1] Estudiante")
    print("[2] Empleado")
    print("[3] Cliente frecuente")
    tipo_usuario = int(input())

    precio_final = 0.0

    if tipo_usuario == 1:
        descuento = 0.10
    elif tipo_usuario == 2:
        descuento = 0.15
    elif tipo_usuario == 3:
        descuento = 0.20
    else:
        print("Dato ingresado no valido!")
        descuento = 0.0
    
    precio_final = precio_producto * (1 - descuento)

    if precio_final > 500:
        print("El producto vale mas de 500 asi que se aplica un descuento adicional del 5%")
        descuento_adicional = precio_final * 0.05
        precio_final -= descuento_adicional

    print(f"El total a pagar es: {precio_final:.2f}")

except ValueError:
    print("Error: Por favor, ingrese un valor numérico válido.")
