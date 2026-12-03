<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="aa4b2dc3-ed64-4b61-b33d-cf2f5201318e" name="HTTPFlow.Assertion">
  <nodes>
  <node id="fa806087-5ae8-4cf1-8928-75850392909b" concept="Structure.Concept" name="HTTPFlow.Assertion">
    <properties>
      <key>HTTPFlow.Assertion</key>
      <isAbstract>false</isAbstract>
      <isInterface>false</isInterface>
      <isRoot>true</isRoot>
      <alias></alias>
      <isOfferedInCompletion>true</isOfferedInCompletion>
      <description>An expected response status or text.</description>
      <nameSlot></nameSlot>
      <collapseSlot></collapseSlot>
    </properties>
    <children role="supertypes">
    </children>
    <children role="implements">
    </children>
    <children role="properties">
      <node id="075afd9a-1c9e-43f8-a9cb-550a318524cd" concept="Structure.PropertyDecl" name="type">
        <properties>
          <name>type</name>
          <typeName>HTTPFlow.AssertionType</typeName>
          <defaultValue>Status</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
      <node id="da5ad530-c5b7-4eb6-9333-f25f865cffe0" concept="Structure.PropertyDecl" name="status">
        <properties>
          <name>status</name>
          <typeName>HTTPFlow.HttpStatus</typeName>
          <defaultValue>OK</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
      <node id="839386d8-40d0-4def-aa9f-515c7c238b2d" concept="Structure.PropertyDecl" name="value">
        <properties>
          <name>value</name>
          <typeName>string</typeName>
          <defaultValue>text</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
    </children>
    <children role="children">
    </children>
    <children role="references">
    </children>
  </node>
  </nodes>
</model>
