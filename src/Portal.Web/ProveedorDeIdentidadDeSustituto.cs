// RETIRADO por ADR-007 (CR #4).
//
// Este fichero no declara ningun tipo. El proveedor de identidad de sustitucion
// no se corrige: se retira, porque lo sustituible es el EMISOR (Oidc:Authority)
// y nunca el validador del token. Ninguna clase del portal «hace de usuario».
//
// La identidad se resuelve en Portal.Identity/IdentidadDelPrincipal.cs sobre el
// principal ya validado por el manejador OIDC, y el nivel de permiso se deriva de
// sus claims de grupo y de ningun otro sitio.
