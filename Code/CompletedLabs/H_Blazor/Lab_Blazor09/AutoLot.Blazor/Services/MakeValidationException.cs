// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - MakeValidationException.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services;

public class MakeValidationException(Exception innerException = null)
    : Exception("The selected make is not available. Choose another make or reload the page.", innerException);