// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - CarDriversController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

public class CarDriversController(IAppLogger appLogger, ICarDriverRepo carDriverRepo) : BaseCrudController<CarDriver>(appLogger, carDriverRepo);