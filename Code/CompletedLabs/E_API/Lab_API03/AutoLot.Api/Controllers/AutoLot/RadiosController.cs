// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - RadiosController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

public class RadiosController(IAppLogger appLogger, IRadioRepo radioRepo) : BaseCrudController<Radio>(appLogger, radioRepo);