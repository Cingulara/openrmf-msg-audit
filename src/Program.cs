// Copyright (c) Cingulara LLC 2025 and Tutela LLC 2025. All rights reserved.
// Licensed under the GNU GENERAL PUBLIC LICENSE Version 3, 29 June 2007 license. See LICENSE file in the project root for full license information.
using System;
using System.Text;
using System.Threading.Tasks;
using NLog;
using NLog.Config;
using openrmf_msg_audit.Models;
using openrmf_msg_audit.Classes;
using openrmf_msg_audit.Data;
using Newtonsoft.Json;

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace openrmf_msg_audit
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Configure MongoDB GUID serialization for legacy compatibility
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.CSharpLegacy));

            LogManager.Configuration = new XmlLoggingConfiguration($"{AppContext.BaseDirectory}nlog.config");

            var logger = LogManager.GetLogger("openrmf-msg-audit");
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("LOGLEVEL"))) // default
                LogManager.Configuration.Variables["logLevel"] = "Warn";
            else if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("LOGLEVEL"))) {
                switch (Environment.GetEnvironmentVariable("LOGLEVEL"))
                {
                    case "5":
                        LogManager.Configuration.Variables["logLevel"] = "Critical";
                        break;
                    case "4":
                        LogManager.Configuration.Variables["logLevel"] = "Error";
                        break;
                    case "3":
                        LogManager.Configuration.Variables["logLevel"] = "Warn";
                        break;
                    case "2":
                        LogManager.Configuration.Variables["logLevel"] = "Info";
                        break;
                    case "1":
                        LogManager.Configuration.Variables["logLevel"] = "Debug";
                        break;
                    case "0":
                        LogManager.Configuration.Variables["logLevel"] = "Trace";
                        break;
                    default:
                        LogManager.Configuration.Variables["logLevel"] = "Warn";
                        break;
                }
            }
            LogManager.ReconfigExistingLoggers();

            await using var client = RecordGenerator.GetNATSClient();
            await client.Connection.ConnectAsync();

            logger.Info("setting up the OpenRMF new audit subscriptions");
            await foreach (var message in client.SubscribeAsync<byte[]>("openrmf.audit.>"))
            {
                try {
                    message.EnsureSuccess();
                    // print the message
                    logger.Info("New NATS subject: {0}", message.Subject);
                    
                    // setup the MondoDB connection
                    Settings s = new Settings();
                    if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DBTYPE")) || Environment.GetEnvironmentVariable("DBTYPE").ToLower() == "mongo") {
                        s.ConnectionString = Environment.GetEnvironmentVariable("DBCONNECTION");
                        s.Database = Environment.GetEnvironmentVariable("DB");
                    }
                    // setup the database repo for systems
                    AuditRepository _auditRepo = new AuditRepository(s);
                    Audit newAudit = JsonConvert.DeserializeObject<Audit>(Compression.DecompressString(Encoding.UTF8.GetString(message.Data)));
                    logger.Info("Saving Audit Information for {0}", newAudit.program, newAudit.action, newAudit.auditId);
                    _auditRepo.AddAudit(newAudit);
                    logger.Info("Saved Audit Information for {0}", newAudit.program, newAudit.action, newAudit.auditId);
                    _auditRepo = null;
                    newAudit = null;
                }
                catch (Exception ex) {
                    // log it here
                    logger.Error(ex, "Error saving new audit information for subject {0}", message.Subject);
                }
            }
        }
    }
}
