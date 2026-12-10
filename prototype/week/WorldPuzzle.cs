internal sealed record WorldSpec(
    string SourceName,
    string SourceDialogue,
    string Item,
    string ItemDescription,
    string TargetName,
    string LockedDialogue,
    string ResolvedDialogue,
    string RestoredDialogue);

internal static class WorldPuzzle
{
    internal static WorldSpec For(int day) => day switch
    {
        1 => new(
            "Fuselaje sin balizas",
            "El impacto no apagó toda la nave: algunas luces responden y otras solo reflejan el cielo. ECO: «Antes de reparar, quiero una señal que podamos medir». El terminal aún tiene una sonda de diagnóstico.",
            "Sonda de contacto",
            "Un pequeño palpador del terminal. Repasa las líneas de la piedra sin alimentarla ni desmontarla.",
            "Piedra vitrificada",
            "Tres vetas atraviesan la piedra. Una brilla, otra está oscura y la tercera tiembla. A simple vista no sabes si la causa está en la piedra o en el lector.",
            "La sonda toca cada veta por separado. ECO distingue un canal activo, uno ausente y otro que responde mal. «Ahora sí: tenemos tres observaciones, no una suposición». La piedra abre el fragmento 001.",
            "Quedaron registradas tres señales distintas. El fragmento 001 sigue accesible."),
        2 => new(
            "Raíz que se bifurca",
            "Dos raíces se separan junto al tronco y se cruzan otra vez más abajo. ECO: «La indicación “a la izquierda” no sirve si no sabemos desde dónde miramos». Hay un cordel en el mojón del sendero.",
            "Cordel con nudos",
            "El nudo más grande marca el punto de partida. Los demás permiten seguir la misma ruta desde un punto fijo.",
            "Madera fosilizada",
            "En la madera hay dos marcas iguales. La más cercana no conduce a ninguna ranura; falta reconstruir el trayecto desde el comienzo.",
            "Anclas el cordel en el mojón y lo sigues hasta la bifurcación. La segunda marca, no la más cercana, coincide con la ranura. ECO: «La ruta ya no depende de dónde te pusiste».",
            "El cordel sigue atado al origen. Ya puedes repetir el recorrido sin adivinar."),
        3 => new(
            "Consola compartida",
            "El panel de la cabina tiene dos canales activos. La señal de uno se mezcla con la del otro cuando apoyas los dedos en el metal. Bajo el asiento queda un receptáculo blindado.",
            "Receptáculo blindado",
            "Encierra una sola pieza y deja el lector fuera. Lo que pase dentro no debería depender de las señales vecinas.",
            "Placa de la cabina",
            "La placa responde, pero cada destello de la consola altera su patrón. No puedes saber qué señal nació aquí.",
            "Dentro del receptáculo, la placa repite la misma pulsación tres veces sin interferencias. ECO: «No arreglamos el ruido del resto de la nave. Aislamos lo que queríamos comprobar».",
            "La placa conserva su patrón cuando se aísla de la consola. El fragmento está disponible."),
        4 => new(
            "Registro mojado del fuselaje",
            "El agua ha desplazado una pista metálica. Debajo hay una impresión antigua que conserva el contorno bueno. En el borde seco, encuentras una lámina de transferencia todavía utilizable.",
            "Lámina de transferencia",
            "Copia el contorno de una sola pista. No sustituye el tablero ni borra anotaciones de otras personas.",
            "Caja de registros",
            "La tapa sigue cerrada. Dos de sus trazos encajan; uno fue movido hace poco y la marca del desplazamiento todavía se ve.",
            "Transfieres solo el trazo dañado desde la impresión antigua. Los otros dos quedan tal como estaban. La caja se abre. ECO: «Recuperamos el cambio que falló sin deshacer todo el trabajo».",
            "El trazo dañado ya volvió a su posición; los demás cambios se mantienen."),
        5 => new(
            "Mesa del refugio",
            "En las vasijas pequeñas hay marcas que cualquiera podía leer. La grande conserva algo bajo un sello aparte. ECO: «Podemos estudiar las marcas comunes sin abrir ese compartimento». Junto al fuego hay un tapón intacto.",
            "Tapón de arcilla",
            "Cubre el hueco interior sin ocultar las marcas exteriores. Sirve para separar lo público de lo reservado.",
            "Vasija sellada",
            "La boca se ha rajado por un lado. Si giras la vasija para estudiar el dibujo, el contenido reservado quedaría expuesto.",
            "Cubres el hueco y giras la vasija. Las marcas exteriores aparecen completas mientras el contenido queda protegido. ECO: «El lector no necesita ver todo para hacer su trabajo».",
            "El interior sigue cubierto. El símbolo exterior está disponible para cualquiera que lo necesite."),
        6 => new(
            "Banco de calibración",
            "Las agujas del banco llegan a la misma marca, pero alguien las ajustó a mano. ECO: «En otra mesa no tendríamos esas manos». Cerca del cableado se ve una plantilla con tres puntos de apoyo.",
            "Plantilla de arranque",
            "Fija el orden y la posición de las conexiones. Cualquier mesa compatible puede repetir el arranque sin confiar en el ajuste anterior.",
            "Módulo de calibración",
            "En esta mesa, el módulo parece estable. Al desconectarlo, se pierde el ajuste que lo hacía funcionar. Hay que poder repetirlo.",
            "Encajas la plantilla, desconectas el módulo y vuelves a abrir el circuito. La aguja alcanza la misma marca desde un arranque limpio. ECO: «Ahora otra persona lo puede repetir».",
            "La plantilla conserva el procedimiento, no el estado de una sola ejecución."),
        7 => new(
            "Monolitos de la puerta",
            "Los monolitos parpadean como si todo estuviera listo, pero la señal no cambia al tapar un sensor. ECO: «Un indicador bonito no es evidencia». Junto al sendero queda un disco patrón que produce una señal conocida.",
            "Disco patrón",
            "Emite una pulsación de referencia comprobable. Permite comparar una lectura real con el simple destello del indicador.",
            "Ancla del umbral",
            "El ancla asegura que el núcleo está listo. No queda claro si midió algo o si conserva el resultado del último intento.",
            "El ancla registra el pulso del disco y se apaga al retirarlo; vuelve a responder al acercarlo de nuevo. La puerta deja ver el fragmento 007. ECO: «No demos por válida la apertura hasta revisar el núcleo».",
            "El ancla ya respondió al patrón y a su retirada. La evaluación del núcleo todavía debe demostrar el resultado."),
        _ => throw new System.ArgumentOutOfRangeException(nameof(day), day, "El piloto solo incluye los días 1 a 7.")
    };
}
