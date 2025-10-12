using Amazon.CDK;
using Amazon.CDK.AWS.SSM;
using Bookstore.Common;
using EC2 = Amazon.CDK.AWS.EC2;
using RDS = Amazon.CDK.AWS.RDS;

namespace Bookstore.Cdk;

public class DatabaseStackProps : StackProps
{
    public EC2.Vpc Vpc { get; set; }
}

public class DatabaseStack : Stack
{
    private const int DatabasePort = 1433;

    public RDS.DatabaseInstance Database { get; set; }

    internal DatabaseStack(Construct scope, string id, DatabaseStackProps props) : base(scope, id, props)
    {
        var securityGroup = CreateSecurityGroup(props);

        CreateDatabase(props, securityGroup);

        CreateConnectionString();
    }

    private EC2.SecurityGroup CreateSecurityGroup(DatabaseStackProps props)
    {
        return new EC2.SecurityGroup(this, "DatabaseSecurityGroup", new EC2.SecurityGroupProps
        {
            Vpc = props.Vpc,
            Description = "Allow access to the SQL Server instance from the website",
        });
    }

    private void CreateDatabase(DatabaseStackProps props, EC2.SecurityGroup securityGroup)
    {
        Database = new RDS.DatabaseInstance(this, "Database", new RDS.DatabaseInstanceProps
        {
            Vpc = props.Vpc,
            VpcSubnets = new EC2.SubnetSelection
            {
                SubnetType = EC2.SubnetType.PRIVATE_WITH_EGRESS
            },
            // SQL Server 2017 Express Edition, in conjunction with a db.t2.micro instance type,
            // fits inside the free tier for new accounts
            Engine = RDS.DatabaseInstanceEngine.SqlServerEx(RDS.SqlServerEngineVersion.VER_15_00_4073_23_V1),
            Port = DatabasePort,
            SecurityGroups = new[]
            {
                securityGroup
            },
            InstanceType = EC2.InstanceType.Of(EC2.InstanceClass.BURSTABLE3, EC2.InstanceSize.SMALL),

            InstanceIdentifier = $"{Constants.AppName}Database",

            // As this is a sample app, turn off automated backups to avoid any storage costs
            // of automated backup snapshots. It also helps the stack launch a little faster by
            // avoiding an initial backup.
            BackupRetention = Duration.Seconds(0)
        });
    }

    private void CreateConnectionString()
    {
        var password = Database.Secret.SecretValueFromJson("password");
        var server = Database.Secret.SecretValueFromJson("host");
        var userId = Database.Secret.SecretValueFromJson("username");
        var database = Database.Secret.SecretValueFromJson("dbInstanceIdentifier");

        _ = new StringParameter(this, "DatabaseConnectionStringSSMParameter", new StringParameterProps
        {
            ParameterName = $"/{Constants.AppName}/Database/ConnectionStrings/BookstoreDatabaseConnection",
            StringValue = $"Server={server};Database={database};User Id={userId};Password={password};"
        });
    }
}
