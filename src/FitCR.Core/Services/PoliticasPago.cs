namespace FitCR.Services;

/// <summary>
/// Contiene los terminos, condiciones y politicas legales vigentes para el servicio de pagos en linea de Fit.CR.
/// </summary>
public static class PoliticasPago
{
    /// <summary>
    /// Titulo oficial del documento de politicas de pago en linea.
    /// </summary>
    public const string Titulo = "Politicas para Pago en Linea - Fit.CR Centro de Entrenamiento S.A.";

    /// <summary>
    /// Parrafo introductorio sobre el alcance del servicio tecnologico de pagos de Fit.CR.
    /// </summary>
    public const string Introduccion =
        "A continuacion, se detallan los terminos y condiciones bajo las cuales se regira el servicio de pagos en linea de " +
        "Fit.CR Centro de Entrenamiento S.A. (en adelante FIT.CR, Cedula Juridica 3-101-845210, Heredia, Costa Rica), " +
        "para lo cual la empresa provee la plataforma tecnologica con el fin de ofrecer este servicio a sus miembros activos.";

    /// <summary>
    /// Aviso previo al boton de formalizacion antes de enlazar con la pasarela bancaria o validar el comprobante.
    /// </summary>
    public const string AvisoFormalizacion =
        "Si realmente desea cancelar la transaccion indicada, al presionar el boton 'Formalizar Pago' su solicitud sera procesada " +
        "mediante la interfaz segura preparada para la pasarela bancaria externa (IPasarelaPagos) o quedara validada con su comprobante.";

    /// <summary>
    /// Clausulas numeradas que el miembro debe aceptar antes de formalizar un pago en linea.
    /// </summary>
    public static IReadOnlyList<string> Clausulas { get; } =
    [
        "1. El USUARIO declara y garantiza que es juridicamente capaz de realizar el procedimiento y que esta facultado para hacer uso del mismo. Asimismo, declara conocer y aceptar todas las condiciones, obligaciones, terminos y requisitos previstos en estas politicas, cuyo uso implica su aceptacion legal.",
        "2. FIT.CR devolvera el dinero de forma proporcional o total en caso de cancelacion definitiva de servicios contratados o cierre de clases grupales cubiertas. La devolucion se gestionara mediante transferencia bancaria o nota de credito previa revision administrativa.",
        "3. Con esta declaracion, el USUARIO manifiesta conocer y aceptar que cuando gestione pagos o activaciones de planes sin haber cumplido los requisitos previos aplicables (como estado activo o validacion administrativa), podran aplicarse ajustes o cargos administrativos segun el reglamento vigente de FIT.CR.",
        "4. El USUARIO puede realizar el pago de su mensualidad pendiente mediante las modalidades digitales habilitadas por FIT.CR dentro del plazo de 24 horas desde que inicia la orden de pago; posterior a este tiempo, la sesion de cobro expira y debera generarse una nueva solicitud.",
        "5. Se aclara que la utilizacion del modulo 'Pagos en Linea FIT.CR' no tiene un recargo adicional por uso de plataforma para el USUARIO. Los posibles costos por comision o tipo de cambio son determinados exclusivamente por la entidad bancaria mediante la cual realice la transaccion.",
        "6. El USUARIO mantendra a su propio costo el equipo, navegador y servicios de internet necesarios para utilizar el pago en linea. FIT.CR no se hara responsable por fallas de conectividad o disponibilidad del dispositivo utilizado por el cliente.",
        "7. FIT.CR no se hara responsable por el uso indebido de credenciales por terceros. Es responsabilidad del USUARIO mantener la confidencialidad de su clave de acceso en FIT.CR y de sus llaves o dispositivos bancarios; ademas, FIT.CR nunca solicita ni almacena numeros completos de tarjeta ni codigos CVV.",
        "8. Es responsabilidad del USUARIO suministrar informacion veraz, completa y correcta (incluyendo referencias de transferencia o SINPE Movil). Cualquier falsedad o alteracion de comprobantes dara derecho a FIT.CR a suspender el suministro de servicios de inmediato sin responsabilidad alguna.",
        "9. FIT.CR no se responsabiliza cuando el pago en linea no pueda completarse por causas atribuibles al USUARIO o a su entidad financiera, tales como cuentas cerradas o embargadas, insuficiencia de fondos, limites diarios de tarjeta o errores de digitacion externos.",
        "10. La utilizacion de este servicio de pagos implica la aceptacion plena de todas y cada una de las disposiciones incluidas en este Aviso Legal. Si el USUARIO no esta de acuerdo con estas condiciones, no debera utilizar el pago en linea y podra cancelar de contado directamente en recepcion con Administracion.",
        "11. Es entendido que FIT.CR podra actualizar, modificar o adicionar estas politicas mediante aviso en su plataforma web. Al marcar la casilla 'Acepto los terminos y condiciones', seleccionar la transaccion y presionar 'Formalizar Pago', el USUARIO acepta expresamente todo lo aqui contenido."
    ];
}
