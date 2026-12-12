namespace QuoteHub.Domain.Messages;

public static class Message
{
    public const string ValidationFailed = "Uno o más campos no son válidos.";
    public const string InvalidRequestValue = "Falta un campo obligatorio o el valor no tiene el formato esperado.";
    public const string UnexpectedError = "Ocurrió un error inesperado. Si persiste, comunícate con soporte indicando el correlation_id.";

    public const string PageInvalid = "La página debe ser mayor o igual a 1.";
    public const string PageSizeInvalid = "El tamaño de página debe estar entre 1 y 100.";
    public const string SortOrderInvalid = "El orden debe ser asc o desc.";

    public const string TenantCreated = "El espacio de trabajo se creó correctamente.";
    public const string TenantsListed = "Espacios de trabajo consultados correctamente.";
    public const string TenantRetrieved = "Espacio de trabajo consultado correctamente.";
    public const string TenantUpdated = "El espacio de trabajo se actualizó correctamente.";
    public const string TenantDeleted = "El espacio de trabajo se eliminó correctamente y sus usuarios ya no pueden ingresar.";
    public const string TenantNotFound = "El espacio de trabajo no existe.";
    public const string TenantAlreadyInactive = "El espacio de trabajo ya está inactivo.";
    public const string TenantSortByInvalid = "Solo se puede ordenar por name, document_number, status o created_at.";
    public const string TenantDocumentNumberFilterInvalid = "La identificación solo admite dígitos.";
    public const string TenantDocumentAlreadyRegistered = "La identificación ya está registrada en otro espacio de trabajo.";
    public const string TenantJuridicaRequiresNit = "Una persona jurídica debe identificarse con NIT.";
    public const string TenantNaturalRequiresCc = "Una persona natural debe identificarse con cédula de ciudadanía (CC).";
    public const string TenantLegalNameRequired = "La razón social es obligatoria para una persona jurídica.";
    public const string TenantLegalNameNotAllowed = "Una persona natural no lleva razón social.";
    public const string TenantVerificationDigitRequired = "El dígito de verificación es obligatorio para un NIT.";
    public const string TenantVerificationDigitInvalid = "El dígito de verificación no corresponde al NIT.";
    public const string TenantVerificationDigitNotAllowed = "Una persona natural no lleva dígito de verificación.";
    public const string TenantNitLengthInvalid = "El NIT debe tener exactamente 9 dígitos, sin el dígito de verificación.";
    public const string CcLengthInvalid = "La cédula debe tener entre 6 y 10 dígitos.";
    public const string TenantRutRequired = "El RUT no puede estar vacío.";
    public const string TenantRutInvalid = "El RUT debe tener 9 o 10 dígitos, sin puntos, espacios ni guiones.";
    public const string TenantRutsTooMany = "Se pueden registrar máximo 10 RUT.";
    public const string TenantRutsDuplicated = "No se puede registrar el mismo RUT más de una vez.";

    public const string UserAdminDocumentNumberRequired = "La cédula del administrador inicial es obligatoria para una persona jurídica.";
    public const string UserAdminFullNameRequired = "El nombre del administrador inicial es obligatorio para una persona jurídica.";
    public const string UserEmailAlreadyRegistered = "El correo ya está registrado para otro usuario.";
    public const string UserTemporaryPasswordEqualsEmail = "La contraseña temporal no puede ser igual al correo.";
    public const string UserAlreadyInTenant = "La persona ya pertenece a este espacio de trabajo.";
    public const string UserInactiveInTenant = "La persona ya está registrada en este espacio de trabajo, pero inactiva. Reactívala desde su edición.";
    public const string UserCreated = "El usuario se creó correctamente.";
    public const string UsersListed = "Usuarios consultados correctamente.";
    public const string UserRetrieved = "Usuario consultado correctamente.";
    public const string UserUpdated = "El usuario se actualizó correctamente.";
    public const string UserDeleted = "El usuario se eliminó correctamente y ya no puede ingresar a este espacio de trabajo.";
    public const string UserNotFound = "El usuario no existe en este espacio de trabajo.";
    public const string UserAlreadyInactive = "El usuario ya está inactivo.";
    public const string UserCannotChangeOwnAccess = "No puedes cambiar tu propio rol ni desactivar o eliminar tu propio usuario.";
    public const string UserDocumentNumberRequired = "La cédula es obligatoria.";
    public const string UserFullNameRequired = "El nombre completo es obligatorio.";
    public const string UserSortByInvalid = "Solo se puede ordenar por name, email, role, status o created_at.";
    public const string UserRoleFilterInvalid = "El rol debe ser admin, supervisor o vendedor.";

    public const string QuoteReasonCreated = "El motivo de cotización se creó correctamente.";
    public const string QuoteReasonsListed = "Motivos de cotización consultados correctamente.";
    public const string QuoteReasonRetrieved = "Motivo de cotización consultado correctamente.";
    public const string QuoteReasonUpdated = "El motivo de cotización se actualizó correctamente.";
    public const string QuoteReasonDeleted = "El motivo de cotización se eliminó correctamente y ya no estará disponible para nuevas cotizaciones.";
    public const string QuoteReasonNotFound = "El motivo de cotización no existe en este espacio de trabajo.";
    public const string QuoteReasonAlreadyInactive = "El motivo de cotización ya está inactivo.";
    public const string QuoteReasonNameAlreadyRegistered = "Ya existe un motivo con ese nombre en este espacio de trabajo (puede estar inactivo).";
    public const string QuoteReasonAbbreviationAlreadyRegistered = "La abreviación ya la usa otro motivo de este espacio de trabajo (puede estar inactivo).";
    public const string QuoteReasonNameRequired = "El nombre es obligatorio.";
    public const string QuoteReasonAbbreviationRequired = "La abreviación es obligatoria.";
    public const string QuoteReasonAbbreviationInvalid = "La abreviación debe tener exactamente 2 letras, sin números, espacios ni símbolos.";
    public const string QuoteReasonDescriptionRequired = "La descripción es obligatoria.";
    public const string QuoteReasonSortByInvalid = "Solo se puede ordenar por name, abbreviation, status o created_at.";

    public const string WorkspacesListed = "Espacios de trabajo consultados correctamente.";
    public const string SignInRegistered = "Ingreso registrado correctamente.";
}
