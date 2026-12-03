<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="de963eea-2fa4-4252-ab0e-ea1b876234a5" name="known-requests">
  <nodes>
    <node id="ae8180e9-448a-4423-b644-885c4b74e657" concept="HTTPFlow.ApiCollection">
      <properties>
        <name>Shared</name>
      </properties>
      <children role="requests">
            <node id="f76e2925-fabd-4430-8529-930cfab18700" concept="HTTPFlow.Request">
              <properties>
                <name>Health</name>
                <method>GET</method>
                <url>/health</url>
              </properties>
            </node>
      </children>
    </node>
  </nodes>
</model>
