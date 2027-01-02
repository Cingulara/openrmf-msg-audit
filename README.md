![.NET Core Build and Test](https://github.com/Cingulara/openrmf-msg-audit/workflows/.NET%20Core%20Build%20and%20Test/badge.svg)

# openrmf-msg-audit
Messaging service to listen for and record all auditable actions across OpenRMF.
* openrmf.audit.> means any audit record we will read and save

## Running the NATS docker images
* docker run --rm --name nats-main -p 4222:4222 -p 6222:6222 -p 8222:8222 nats:2.15.4-alpine3.25
* this is the default and lets you run a NATS server version 2.x (as of 12/2026)
* just runs in memory and no streaming (that is separate)

## What is required
* .NET 10.x
* running `dotnet add package NATS.Net` to add the package
* dotnet restore to pull in all required libraries
* The C# NATS.Net library 

## Making your local Docker image
* make docker
* make dockerhub

## creating the database user
* ~/mongodb/bin/mongo 'mongodb://root:myp2ssw0rd@localhost'
* use admin
* db.createUser({ user: "openrmfaudit" , pwd: "openrmf1234!", roles: ["readWriteAnyDatabase"]});
* use openrmfaudit
* db.createCollection("Audits");

## connecting to the database collection straight
~/mongodb/bin/mongo 'mongodb://openrmfaudit:openrmf1234!@localhost/openrmfaudit?authSource=admin'

## List out the Audits you have inserted/updated
db.Audits.find();