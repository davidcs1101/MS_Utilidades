namespace Utilidades
{
    public static class Textos
    {
        public static class Generales
        {
            public const string MENSAJE_ERROR_SERVIDOR = "Error inesperado en el servidor.";
            public const string MENSAJE_REGISTRO_ACTUALIZADO = "La actualización se ha realizado correctamente.";
            public const string MENSAJE_REGISTRO_CREADO = "El registro se ha creado correctamente.";
            public const string MENSAJE_REGISTRO_ELIMINADO = "El registro se ha eliminado correctamente.";
            public const string MENSAJE_REGISTRO_NO_ELIMINADO = "El proceso de eliminación no retornó filas afectadas, no se eliminó el registro.";
            public const string MENSAJE_NO_EXISTE_ID = "No existe un registro con el Id indicado.";
            public const string MENSAJE_CORREO_ENVIADO_OK = "La notificación de se ha enviado correctamente.";
            public const string MENSAJE_CORREO_ENVIADO_ERROR = "No se ha podido enviar la notificación de correo electrónico.";
            public const string MENSAJE_CORREO_CONFIGURACION_ERROR = "Todos los datos de configuración de correo electrónico deben estar diligenciados en AppSettings.";
            public const string MENSAJE_CORREO_ADJUNTOS_ERROR = "Error al procesar datos adjuntos del correo.";
            public const string MENSAJE_ERROR_CONSUMO_SERVICIO = "Error al consumir el servicio.";
            public const string MENSAJE_ERROR_CONSUMO_SERVICIO_EXTERNO = "Error al consumir el servicio externo.";
            public const string MENSAJE_TOKEN_SIN_USUARIOID = "No se encontró el 'UsuarioId' en el token JWT.";
            public const string MENSAJE_TOKEN_SIN_GRUPO = "No se encontró el CodigoGrupo en el token JWT.";

            public const string VALIDA_CAMPO_OBLIGATORIO = "El dato es obligatorio.";
            public const string VALIDA_VALOR_EXCEDE_LONGITUD = "El valor ingresado supera la longitud máxima permitida.";
            public const string VALIDA_CORREO_NO_VALIDO = "El correo electrónico no es válido.";

            public static string MENSAJE_MAESTROEXTERNO_NO_EXISTE_EN_CODIGOMAESTRO(string codigoCatalogo, string codigo)
                => $"No existe un parámetro externo con el código {codigo} en el catálogo {codigoCatalogo}.";

            public static string MENSAJE_MAESTROEXTERNO_INACTIVO(string  servicioOrigen, string codigoMaestro, string dato)
                => $"El dato {dato} se encuentra inactivo. Origen: {servicioOrigen} - Catálogo: {codigoMaestro}.";

            public static string MENSAJE_PERMISO_NO_AUTORIZADO(string codigoPermiso, string codigoGrupo = "")
                => $"El usuario no tiene permiso para acceder al recurso solicitado. grupo: {codigoGrupo} - permiso: {codigoPermiso}";

            public const string MENSAJE_VALOR_EN_CENTAVOS_NEGATIVO = "El valor no puede ser negativo.";
            public const string MENSAJE_URL_WEBHOOK_INVALIDA = "La URL del webhook debe ser una URL absoluta http o https y no puede incluir usuario ni contraseña.";
        }



        #region REG_Mensajes del microservicio de Seguridad
        public static class Usuarios
        {
            public const string MENSAJE_LOGIN_INCORRECTO = "Usuario o contraseña inválida.";
            public const string MENSAJE_LOGIN_SEDE_INCORRECTO = "Asociación de usuario y sede no válida.";
            public const string MENSAJE_TOKEN_INCORRECTO = "El token no contiene UsuarioId válido.";
            public const string MENSAJE_TOKEN_USUARIO_INCORRECTO = "El UsuarioId del token no coincide con el UsuarioId de la solicitud.";

            public const string MENSAJE_USUARIO_NOMBRE_EXISTE = "Ya existe un registro de usuario con el mismo nombre de usuario que está intentando crear.";
            public const string MENSAJE_USUARIO_EMAIL_EXISTE = "Ya existe otro registro de usuario con el mismo email de usuario que está intentando asignar.";
            public const string MENSAJE_USUARIO_DOCUMENTO_EXISTE = "Ya existe un registro de usuario con el mismo número de documento y tipo de documento de usuario que está intentando crear.";
            public const string MENSAJE_USUARIO_NO_EXISTE_ID = "No existe un registro de usuarios con el Id indicado.";
            public const string MENSAJE_USUARIO_NO_EXISTE_NOMBRE = "No existe un registro de usuarios con el nombre de usuario indicado.";
            public const string MENSAJE_USUARIO_NO_CAMBIO_CLAVE = "El usuario no ha realizado el cambio de clave. No tienes permiso para realizar la acción.";

            public const string MENSAJE_USUARIO_AUDITORIA_NO_EXISTE_ID = "El usuario indicado en el campo de auditoría no existe (usuario que crea, actualiza, o elimina).";
            public const string MENSAJE_USUARIO_NO_TIENE_GRUPO_DIRECTO = "El usuario no cuenta con un grupo directamente asociado.";
            public const string MENSAJE_USUARIO_NO_TIENE_GRUPO_INTEGRACION = "El usuario no pertenece al grupo MSINTEGRACION.";
            public const string MENSAJE_USUARIO_INACTIVO = "El usuario se encuentra inactivo.";
        }

        public static class UsuariosSedesGrupos
        {
            public const string MENSAJE_USUARIOSEDEGRUPO_NO_EXISTE_ID = "No existe un registro de UsuariosSedesGrupos con el Id indicado.";
            public const string MENSAJE_USUARIOSEDEGRUPO_NO_TIENE_SEDES_ACTIVAS = "El usuario indicado no tiene sedes asociadas en estado activo.";
            public const string MENSAJE_USUARIOSEDEGRUPO_YA_TIENE_SEDE_ASOCIADA = "El usuario indicado ya se encuentra asignado a la sede.";
            public const string MENSAJE_USUARIOSEDEGRUPO_NO_EXISTE_USUARIO_SEDE = "No existe un registro de UsuariosSedesGrupos con el UsuarioId y SedeId indicado.";
            public const string MENSAJE_USUARIOSEDEGRUPO_ASOCIACION_INACTIVA = "La asociadas de usuario y sede se encuentra inactiva.";
        }

        public static class Grupos
        {
            public const string MENSAJE_GRUPO_NO_EXISTE_ID = "No existe un registro de grupos con el Id indicado.";
            public const string MENSAJE_GRUPO_CODIGO_EXISTE = "Ya existe un registro de grupos con el mismo código de grupo que está intentando crear.";
            public const string MENSAJE_GRUPO_NO_EXISTE_CODIGO = "No existe un registro de grupos con el código de grupo indicado.";
        }

        public static class Programas
        {
            public const string MENSAJE_PROGRAMA_NO_EXISTE_ID = "No existe un registro de programas con el Id indicado.";
            public const string MENSAJE_PROGRAMA_CODIGO_EXISTE = "Ya existe un registro de programas con el mismo código de programa que está intentando crear.";
            public const string MENSAJE_PROGRAMA_NO_EXISTE_CODIGO = "No existe un registro de programas con el código de programa indicado.";
        }

        public static class Acciones
        {
            public const string MENSAJE_ACCION_NO_EXISTE_ID = "No existe un registro de acciones con el Id indicado.";
            public const string MENSAJE_ACCION_CODIGO_EXISTE = "Ya existe un registro de acciones con el mismo código de acción que está intentando crear.";
            public const string MENSAJE_ACCION_NO_EXISTE_CODIGO = "No existe un registro de acciones con el código de acción indicado.";
        }

        public static class Permisos
        {
            public const string MENSAJE_PERMISO_NO_EXISTE_ID = "No existe un registro de permisos con el Id indicado.";
            public static string MENSAJE_PERMISO_INACTIVO(string codigo) => $"El código de permiso de usuario ({codigo}) se encuentra inactivo.";
            public static string MENSAJE_PERMISO_NO_EXISTE_CODIGO(string codigo) => $"No existe un registro de permisos con el código de permiso indicado. ({codigo})";
            public const string MENSAJE_PERMISO_CODIGO_EXISTE = "Ya existe un registro de permiso con el código programa y código de acción que está intentando crear.";
        }

        public static class GruposPermisos
        {
            public const string MENSAJE_GRUPOPERMISO_NO_EXISTE_ID = "No existe un registro de grupos permisos con el Id indicado.";
            public const string MENSAJE_GRUPOPERMISO_YA_EXISTE = "Ya existe un registro de grupos permisos con el mismo grupo y permiso que está intentando crear.";
            public const string MENSAJE_GRUPOPERMISO_NO_EXISTE_GRUPO_PERMISO = "No existe un registro de grupos permisos con el mismo grupo y permiso indicado.";
        }
        #endregion


        #region REG_Textos del microservicio DatosComunes
        public static class Listas
        {
            public const string MENSAJE_LISTA_NO_EXISTE_ID = "No existe un registro de listas con el Id indicado.";
            public const string MENSAJE_LISTA_CODIGO_EXISTE = "Ya existe un registro de listas con el mismo código de lista que está intentando crear.";
            public const string MENSAJE_LISTA_NO_EXISTE_CODIGO = "No existe un registro de listas con el código de lista indicado.";
        }

        public static class ListasDetalles
        {
            public const string MENSAJE_LISTADETALLE_NO_EXISTE_ID = "No existe un registro de listas detalles con el Id indicado.";
            public static string MENSAJE_LISTADETALLE_NO_EXISTE_EN_CODIGOLISTA(string CodigoLista, string CodigoListaDetalle) => 
                $"El código de lista detalle indicado: {CodigoListaDetalle}, no se encuentra asociado a la lista {CodigoLista}.";
            public static string MENSAJE_LISTADETALLE_NO_EXISTE_EN_CODIGOCONSTANTE(string codigoConstante, string CodigoListaDetalle) =>
                $"El código de lista detalle indicado: {CodigoListaDetalle}, no se encuentra asociado a la constante {codigoConstante}.";
            public const string MENSAJE_LISTADETALLE_CODIGO_EXISTE = "Ya existe un registro de listas detalle con el Id de lista y el código de detalle que está intentando crear.";
            public const string MENSAJE_LISTADETALLE_NO_EXISTE_CODIGO = "No existe un registro de listas detalle con el Id de lista y el código de detalle indicado.";
        }

        public static class DatosConstantes
        {
            public const string MENSAJE_DATOCONSTANTE_NO_EXISTE_ID = "No existe un registro de datos constantes con el Id indicado.";
            public const string MENSAJE_DATOCONSTANTE_CODIGO_EXISTE = "Ya existe un registro de datos constantes con el mismo código de dato constante que está intentando crear.";
            public const string MENSAJE_DATOCONSTANTE_NO_EXISTE_CODIGO = "No existe un registro de datos constantes con el código de dato constante indicado.";
            public const string MENSAJE_DATOCONSTANTE_LISTA_NO_EXISTE_CODIGO = "El Id de lista, asociado al código de dato constante indicado, no tiene asociado un registro en listas detalles con el código lista detalle indicado.";
        }

        public static class DatosConstantesDetalles
        {
            public const string MENSAJE_DATOCONSTANTEDETALLE_LISTADETALLE_YA_EXISTE = "Ya existe un registro de datos constante detalle con el Id de datos constante y el Id de listas detalle que está intentando crear.";
            public const string MENSAJE_DATOCONSTANTEDETALLE_LISTADETALLE_NO_EXISTE_ID = "No existe un registro de datos constante detalle con el Id indicado.";
        }

        public static class Geografia
        {
            public const string MENSAJE_MUNICIPIO_NO_EXISTE_CODIGO = "No existe un registro de municipios con el código de municipio indicado.";
        }
        #endregion


        #region REG_Textos del microservicio empresas
        public static class Empresas
        {
            public const string MENSAJE_EMPRESA_NO_EXISTE_ID = "No existe un registro de empresas con el Id indicado.";
            public const string MENSAJE_EMPRESA_DOCUMENTO_EXISTE = "Ya existe un registro de empresas con el mismo documento y tipo de identificación que está intentando crear.";
            public const string MENSAJE_EMPRESA_VERIFICADA = "La empresa se ha verificado de manera correcta.";
            public const string MENSAJE_EMPRESA_YA_VERIFICADA = "La empresa ya se encuentra verificada.";
            public const string MENSAJE_EMPRESA_EXCEDE_CANTIDAD_SEDES = "El consecutivo para la nueva sede supera la cantidad de sedes permitidas para la empresa.";
            public const string MENSAJE_EMPRESA_INACTIVA = "El registro de empresa se encuentra inactivo.";
            public const string MENSAJE_EMPRESA_DOCUMENTO_NO_EXISTE = "No existe un registro de empresas con el documento y tipo de identificación indicados.";
        }

        public static class Sedes
        {
            public const string MENSAJE_SEDE_NO_EXISTE_ID = "No existe un registro de sedes con el Id indicado.";
            public const string MENSAJE_SEDE_INACTIVA = "El registro de sede se encuentra inactivo.";
        }

        public static class SedesSalud
        {
            public const string MENSAJE_SEDESALUD_SEDE_YA_EXISTE = "Ya existe un registro de sede salud con el Id de sede que está intentando crear.";
            public const string MENSAJE_SEDESALUD_NO_EXISTE_ID = "No existe un registro de sede de salud con el Id indicado.";
            public const string MENSAJE_SEDESALUD_CODIGOHABILITACION_EXISTE = "Ya existe un registro de sede de salud con el mismo codigo de habilitación y código de sede que está intentando crear.";
        }
        #endregion


        #region REG_Textos del microservicio de Envío de Correos

        public static class Correos
        {
            public const string MENSAJE_CORREO_NO_EXISTE_ID = "No existe un registro de correo con el Id de correo y empresa indicados.";
        }

        public static class Configuraciones
        {
            public const string MENSAJE_CONFIGURACION_NO_EXISTE_ID = "No existe un registro de configuración con el Id de configuración y empresa indicados.";
            public const string MENSAJE_CONFIGURACION_CODIGO_EXISTE = "Ya existe un registro de configuración de correo en la empresa con el mismo código de configuración que está intentando crear.";
            public const string MENSAJE_CONFIGURACION_NO_EXISTE_CODIGO = "No existe un registro de configuración de correo en la empresa con el código de configuración indicado.";
            public const string MENSAJE_CONFIGURACION_INACTIVA = "El código de configuración de correo se encuentra inactivo.";
        }

        public static class Plantillas
        {
            public const string MENSAJE_PLANTILLA_NO_EXISTE_ID = "No existe un registro de plantilla con el Id de plantilla y empresa indicados.";
            public const string MENSAJE_PLANTILLA_CODIGO_EXISTE = "Ya existe un registro de plantillas de correo en la empresa con el mismo código de plantilla que está intentando crear.";
            public const string MENSAJE_PLANTILLA_NO_EXISTE_CODIGO = "No existe un registro de plantillas de correo en la empresa con el código de plantilla indicado.";
            public const string MENSAJE_PLANTILLA_INACTIVA = "El código de plantilla de correo se encuentra inactivo.";
        }

        #endregion


        #region REG_textos para procesos de las colas de solicitudes
        public static class ColasSolicitudes
        {
            //Para manejo de colas en todos los microservicios
            public const string MENSAJE_COLASOLICITUD_YA_PROCESADA = "El registro de solicitud ya fue procesado.";
            public const string MENSAJE_COLASOLICITUD_NO_EXISTE_ID = "No existe un registro de ColasSolicitudes con el Id indicado.";
            public const string MENSAJE_COLASOLICITUD_ERROR_PROCESO = "Error al procesar la cola de solicitudes.";
            public const string MENSAJE_COLASOLICITUD_ERROR_ENCOLAR_HANGFIRE = "Error al tratar de encolar en HangFire.";
        }
        #endregion


        #region REG_Caches de datos
        public static class CacheDatos 
        {
            public const string MENSAJE_CACHE_DATOSCOMUNES_INICIALIZADA = "Caché de datos comunes inicializada.";
            public const string MENSAJE_CACHE_DATOSCOMUNES_ACTUALIZADA = "Caché de datos comunes actualizada";
        }
        #endregion

        #region REG_Textos del microservicio de Pagos en Línea
        public static class ConfiguracionesWompi
        {
            public const string MENSAJE_CONFIGURACIONWOMPI_NO_EXISTE = "No existe una configuración Wompi para la empresa y el código indicados.";
            public const string MENSAJE_CONFIGURACIONWOMPI_INACTIVA = "La configuración Wompi indicada está inactiva.";
            public const string MENSAJE_CONFIGURACIONWOMPI_SIN_LLAVE_PRIVADA = "La configuración Wompi no tiene llave privada.";
            public const string MENSAJE_CONFIGURACIONWOMPI_URL_CHECKOUT_NO_CONFIGURADA = "No está configurada la URL Wompi:UrlCheckout en appsettings.";
            public const string MENSAJE_CONFIGURACIONWOMPI_AMBIENTE_NO_VALIDO = "El ambiente de la configuración Wompi no es válido.";
            public const string MENSAJE_CONFIGURACIONWOMPI_ENLACE_NO_DEVUELTO = "Wompi respondió correctamente, pero no devolvió el identificador del enlace.";
        }
        public static class PagosWompi
        {
            public const string MENSAJE_PAGO_WOMPI_CREADO_CORRECTAMENTE = "Link de pago Wompi creado correctamente.";
            public const string MENSAJE_PAGO_WOMPI_IMPUESTO_INVALIDO = "Cada impuesto debe informar monto en centavos o porcentaje, pero no ambos.";
            public const string MENSAJE_PAGO_WOMPI_MONEDA_NO_VALIDA = "Wompi actualmente admite únicamente COP para links de pago.";
            public const string MENSAJE_PAGO_WOMPI_REFERENCIA_EXCESIVA = "Wompi permite máximo dos referencias de cliente.";
            public const string MENSAJE_PAGO_WOMPI_ID_TRANSACCION_OBLIGATORIO = "El identificador de transacción Wompi es obligatorio.";
            public const string MENSAJE_PAGO_WOMPI_NO_EXISTE_CODIGO_TRANSACCION = "No existe un pago Wompi asociado al código de transacción recibido.";
            public const string MENSAJE_PAGO_WOMPI_EVENTO_NULO = "El evento recibido de Wompi es nulo.";
            public const string MENSAJE_PAGO_WOMPI_EVENTO_SIN_TRANSACCION = "El evento de Wompi no contiene una transacción.";
            public const string MENSAJE_PAGO_WOMPI_EVENTO_SIN_ID_ENLACE = "El evento de Wompi no contiene el identificador del enlace de pago.";
            public const string MENSAJE_PAGO_WOMPI_NO_EXISTE_ID_ENLACE = "No existe un pago Wompi asociado al identificador del enlace recibido.";
            public const string MENSAJE_PAGO_WOMPI_SIN_SECRETO_EVENTOS = "La configuración Wompi no tiene un secreto de integración de eventos.";
            public const string MENSAJE_PAGO_WOMPI_FIRMA_EVENTO_INVALIDA = "La firma del evento recibido de Wompi no es válida.";
            public const string MENSAJE_PAGO_WOMPI_RESPUESTA_SIN_TRANSACCION = "La respuesta del servicio Wompi no contiene datos de transacción.";
            public const string MENSAJE_PAGO_WOMPI_RESPUESTA_SIN_ID_ENLACE = "La respuesta del servicio Wompi no contiene el identificador del enlace de pago.";
            public const string MENSAJE_PAGO_WOMPI_RESPUESTA_SIN_ID_TRANSACCION = "La respuesta de Wompi no contiene el identificador de la transacción.";
            public static string MENSAJE_PAGO_WOMPI_ESTADO_NO_SOPORTADO(string? estado)
                => $"El estado de pago Wompi '{estado}' no está soportado.";
        }
        public static class Ach
        {
            public const string MENSAJE_ACH_CONFIGURACION_CATALOGO_NO_DEFINIDA = "No está definida la configuración ACH que se usará para sincronizar el catálogo de bancos.";
            public const string MENSAJE_ACH_CONFIGURACION_NO_EXISTE = "No existe la configuración ACH indicada para sincronizar el catálogo de bancos.";
            public const string MENSAJE_ACH_CONFIGURACION_INACTIVA = "La configuración ACH indicada está inactiva.";
            public const string MENSAJE_ACH_CONFIGURACION_INCOMPLETA = "La configuración ACH no tiene todos los datos requeridos para consumir el servicio.";
            public const string MENSAJE_ACH_TOKEN_NO_DEVUELTO = "ACH no devolvió un token de acceso válido.";
            public const string MENSAJE_ACH_RESPUESTA_BANCOS_INVALIDA = "La respuesta de ACH no contiene una lista válida de bancos.";
            public const string MENSAJE_ACH_BANCO_SIN_CODIGO = "La respuesta de ACH contiene un banco sin código de entidad financiera.";
            public const string MENSAJE_ACH_URL_NO_CONFIGURADA = "No está configurada la URL base de ACH en appsettings.";
            public const string MENSAJE_ACH_LLAVE_CIFRADO_INVALIDA = "La llave de cifrado ACH no tiene un tamaño válido para AES-256.";
            public const string MENSAJE_ACH_IV_CIFRADO_INVALIDO = "El IV de cifrado ACH no tiene un tamaño válido.";
        }
        public static class Pagos
        {
            public const string MENSAJE_PAGO_NO_EXISTE_ID = "No existe un pago con el identificador indicado.";
        }
        public static class ConfiguracionesAch
        {
            public const string MENSAJE_CONFIGURACIONACH_NO_EXISTE = "No existe una configuración ACH para la empresa y el código indicados.";
            public const string MENSAJE_CONFIGURACIONACH_CODIGO_EXISTE = "Ya existe una configuración ACH con ese código para la empresa.";
        }
        public static class PagosAch
        {
            public const string MENSAJE_PAGO_ACH_CREADO_CORRECTAMENTE = "Transacción de pago creada correctamente.";
            public const string MENSAJE_PAGO_ACH_CONFIGURACION_NO_EXISTE = "No existe una configuración ACH para la empresa y el código indicados.";
            public const string MENSAJE_PAGO_ACH_CONFIGURACION_INACTIVA = "La configuración ACH indicada está inactiva.";
            public const string MENSAJE_PAGO_ACH_CONFIGURACION_SIN_SERVICIO = "La configuración ACH no tiene código de servicio.";
            public const string MENSAJE_PAGO_ACH_CONFIGURACION_SIN_URL_RETORNO = "La configuración ACH no tiene URL de redirección.";
            public const string MENSAJE_PAGO_ACH_EMPRESA_NO_EXISTE = "No existe la información de la empresa para generar el pago.";
            public const string MENSAJE_PAGO_ACH_IDENTIFICACION_COMERCIO_INVALIDA = "Los datos del comercio (tipo de identificación, identificación, nombre o CIIU) no son válidos para crear el pago.";
            public const string MENSAJE_PAGO_ACH_BANCO_NO_EXISTE = "El banco indicado no existe.";
            public const string MENSAJE_PAGO_ACH_BANCO_INACTIVO = "El banco indicado está inactivo.";
            public const string MENSAJE_PAGO_ACH_VALOR_INVALIDO = "El valor del pago debe ser mayor que cero y tener máximo dos decimales.";
            public const string MENSAJE_PAGO_ACH_VALOR_IVA_INVALIDO = "El valor del IVA debe tener máximo dos decimales y no puede superar el valor del pago.";
            public const string MENSAJE_PAGO_ACH_CELULAR_INVALIDO = "El número de celular debe tener 10 dígitos.";
            public const string MENSAJE_PAGO_ACH_CARACTERES_NO_PERMITIDOS = "Los datos del pago no pueden contener el carácter | ni comillas dobles.";
            public const string MENSAJE_PAGO_ACH_TIPO_USUARIO_IDENTIFICACION_INVALIDO = "Para el tipo de usuario company el tipo de identificación debe ser NIT, y para person debe ser diferente de NIT.";
            public const string MENSAJE_PAGO_ACH_MONTO_EXCEDE_LIMITE = "El monto de la transacción excede los límites establecidos para la empresa, por favor comuníquese con la empresa.";
            public const string MENSAJE_PAGO_ACH_BANCO_NO_DISPONIBLE = "La entidad financiera no puede ser contactada para iniciar la transacción, por favor seleccione otra o intente más tarde.";
            public const string MENSAJE_PAGO_ACH_NO_SE_PUDO_CREAR = "No se pudo crear la transacción, por favor intente más tarde o comuníquese con la empresa.";
            public const string MENSAJE_PAGO_ACH_NO_EXISTE_ID = "No existe un pago ACH con el identificador indicado.";
            public const string MENSAJE_PAGO_ACH_NO_EXISTE_CODIGO_TRANSACCION = "No existe un pago ACH asociado al código de transacción recibido.";
            public const string MENSAJE_PAGO_ACH_CONSULTA_EXPIRADA = "El tiempo para consultar esta transacción ha vencido.";
            public const string MENSAJE_PAGO_ACH_SOLICITUD_NO_CREADA = "La transacción de pago no fue creada.";
            public static string MENSAJE_PAGO_ACH_TIPO_IDENTIFICACION_SIN_HOMOLOGACION(string? codigo)
                => $"No existe homologación PSE para el tipo de identificación '{codigo}'.";
            public static string MENSAJE_PAGO_ACH_CONSULTA_ERROR(string? codigoRetorno, string? detalle)
                => $"ACH respondió con error al consultar la transacción. Código: {codigoRetorno}. Detalle: {detalle}";
            public static string MENSAJE_PAGO_ACH_FINALIZACION_ERROR(string? codigoRetorno, string? detalle)
                => $"ACH respondió con error al finalizar la transacción. Código: {codigoRetorno}. Detalle: {detalle}";
            public static string MENSAJE_PAGO_ACH_ESTADO_NO_SOPORTADO(string? estado)
                => $"El estado de transacción ACH '{estado}' no está soportado.";
        }
        #endregion

        #region Webhooks
        public static class Webhooks
        {
            public const string MENSAJE_WEBHOOK_SIN_SECRETO = "No se puede enviar el webhook sin un secreto de firma.";
            public const string MENSAJE_WEBHOOK_SIN_CONFIGURACION = "El webhook no tiene una configuración asociada para obtener el secreto de firma.";
            public const string MENSAJE_WEBHOOK_CONFIGURACION_NO_EXISTE = "No existe la configuración asociada al webhook.";
            public const string MENSAJE_WEBHOOK_CONFIGURACION_SIN_SECRETO = "La configuración no tiene un secreto de firma de webhook. Genere uno con la opción de rotar secreto de webhook antes de usar una URL de webhook.";
            public const string MENSAJE_WEBHOOK_URL_NO_PERMITIDA = "La URL del webhook debe usar https.";
            public const string MENSAJE_WEBHOOK_SECRETO_GENERADO = "El secreto de firma del webhook se generó correctamente. Guárdelo ahora: no se volverá a mostrar y el anterior deja de ser válido.";
            public static string MENSAJE_WEBHOOK_ERROR_ENTREGA(int codigoEstado, string? detalle)
                => $"El destino del webhook respondió con código {codigoEstado}. Detalle: {detalle}";
            public const string MENSAJE_COLAWEBHOOK_NO_EXISTE_ID = "El registro de la cola de webhooks no existe.";
            public const string MENSAJE_COLAWEBHOOK_YA_PROCESADA = "El registro de la cola de webhooks ya fue tomado por otro proceso";
            public const string MENSAJE_COLAWEBHOOK_ERROR_PROCESO = "Error al procesar el registro de la cola de webhooks";
        }
        #endregion
    }
}
