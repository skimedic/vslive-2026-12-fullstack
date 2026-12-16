// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - DriversController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

public class DriversController(IAppLogger appLogger, IDriverRepo driverRepo) : BaseCrudController<Driver>(appLogger, driverRepo);