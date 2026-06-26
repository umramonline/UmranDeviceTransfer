using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Model.Aktest
{

    public class Rootobject
    {
        public Result result { get; set; }
        public Vehicle vehicle { get; set; }
        public Device device { get; set; }
        public bool success { get; set; }
        public string errorMsg { get; set; }
    }

    public class Result
    {
        public Braketest brakeTest { get; set; }
        public Suspensiontest suspensionTest { get; set; }
        public Sidesliptest sideSlipTest { get; set; }
        public Dynotest dynoTest { get; set; }
    }

    public class Braketest
    {
        public Front front { get; set; }
        public Rear rear { get; set; }
        public Park park { get; set; }
        public bool completed { get; set; }
    }

    public class Front
    {
        public Left left { get; set; }
        public Right right { get; set; }
        public int imbalance { get; set; }
        public string imbalanceUnit { get; set; }
        public bool success { get; set; }
    }

    public class Left
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics graphics { get; set; }
    }

    public class Graphics
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Right
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics1 graphics { get; set; }
    }

    public class Graphics1
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Rear
    {
        public Left1 left { get; set; }
        public Right1 right { get; set; }
        public int imbalance { get; set; }
        public string imbalanceUnit { get; set; }
        public bool success { get; set; }
    }

    public class Left1
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics2 graphics { get; set; }
    }

    public class Graphics2
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Right1
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics3 graphics { get; set; }
    }

    public class Graphics3
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Park
    {
        public Left2 left { get; set; }
        public Right2 right { get; set; }
        public int imbalance { get; set; }
        public string imbalanceUnit { get; set; }
        public bool success { get; set; }
    }

    public class Left2
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics4 graphics { get; set; }
    }

    public class Graphics4
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Right2
    {
        public int force { get; set; }
        public string forceUnit { get; set; }
        public int efficiency { get; set; }
        public string efficiencyUnit { get; set; }
        public Graphics5 graphics { get; set; }
    }

    public class Graphics5
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Suspensiontest
    {
        public Front1 front { get; set; }
        public Rear1 rear { get; set; }
        public bool completed { get; set; }
    }

    public class Front1
    {
        public Left3 left { get; set; }
        public Right3 right { get; set; }
    }

    public class Left3
    {
        public int grip { get; set; }
        public string gripUnit { get; set; }
        public int axisWeight { get; set; }
        public string axisWeightUnit { get; set; }
        public Graphics6 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics6
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Right3
    {
        public int grip { get; set; }
        public string gripUnit { get; set; }
        public int axisWeight { get; set; }
        public string axisWeightUnit { get; set; }
        public Graphics7 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics7
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Rear1
    {
        public Left4 left { get; set; }
        public Right4 right { get; set; }
    }

    public class Left4
    {
        public int grip { get; set; }
        public string gripUnit { get; set; }
        public int axisWeight { get; set; }
        public string axisWeightUnit { get; set; }
        public Graphics8 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics8
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Right4
    {
        public int grip { get; set; }
        public string gripUnit { get; set; }
        public int axisWeight { get; set; }
        public string axisWeightUnit { get; set; }
        public Graphics9 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics9
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Sidesliptest
    {
        public Front2 front { get; set; }
        public Rear2 rear { get; set; }
        public bool completed { get; set; }
    }

    public class Front2
    {
        public float slip { get; set; }
        public string slipUnit { get; set; }
        public string slipDirection { get; set; }
        public float testSpeed { get; set; }
        public string testSpeedUnit { get; set; }
        public Graphics10 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics10
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Rear2
    {
        public float slip { get; set; }
        public string slipUnit { get; set; }
        public string slipDirection { get; set; }
        public float testSpeed { get; set; }
        public string testSpeedUnit { get; set; }
        public Graphics11 graphics { get; set; }
        public bool success { get; set; }
    }

    public class Graphics11
    {
        public int interval { get; set; }
        public string intervalUnit { get; set; }
        public int[] series { get; set; }
    }

    public class Dynotest
    {
        public Power power { get; set; }
        public Torque torque { get; set; }
        public bool completed { get; set; }
    }

    public class Power
    {
        public int engine { get; set; }
        public int wheel { get; set; }
        public int loss { get; set; }
        public string powerUnit { get; set; }
        public int performance { get; set; }
        public string performanceUnit { get; set; }
        public Graphics12 graphics { get; set; }
        public int peakPowerRpm { get; set; }
        public string peakPowerRpmUnit { get; set; }
        public int peakPowerSpeed { get; set; }
        public string peakPowerSpeedUnit { get; set; }
    }

    public class Graphics12
    {
        public string xUnit { get; set; }
        public string yUnit { get; set; }
        public int[] seriesX { get; set; }
        public int[] seriesY { get; set; }
    }

    public class Torque
    {
        public int engine { get; set; }
        public int wheel { get; set; }
        public int loss { get; set; }
        public string torqueUnit { get; set; }
        public Graphics13 graphics { get; set; }
        public int peakTorqueRpm { get; set; }
        public string peakTorqueRpmUnit { get; set; }
        public int peakTorqueSpeed { get; set; }
        public string peakTorqueSpeedUnit { get; set; }
    }

    public class Graphics13
    {
        public string xUnit { get; set; }
        public string yUnit { get; set; }
        public int[] seriesX { get; set; }
        public int[] seriesY { get; set; }
    }

    public class Vehicle
    {
        public string plate { get; set; }
        public string VIN { get; set; }
        public string customerName { get; set; }
        public string brand { get; set; }
        public string model { get; set; }
        public string modelYear { get; set; }
        public string fuelType { get; set; }
        public string gear { get; set; }
        public string wd { get; set; }
    }

    public class Device
    {
        public string model { get; set; }
        public string serial { get; set; }
    }


}
