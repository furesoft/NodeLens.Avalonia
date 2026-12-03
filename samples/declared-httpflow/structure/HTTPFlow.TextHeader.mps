<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="4a0c350f-9347-40b0-8a65-aa024c6f68b4" name="HTTPFlow.TextHeader">
  <nodes>
  <node id="dec3eb32-78ed-433a-a1d4-f33350f8cdea" concept="Structure.Concept" name="HTTPFlow.TextHeader">
    <properties>
      <key>HTTPFlow.TextHeader</key>
      <isAbstract>false</isAbstract>
      <isInterface>false</isInterface>
      <isRoot>true</isRoot>
      <alias></alias>
      <isOfferedInCompletion>true</isOfferedInCompletion>
      <description>A header with a literal value.</description>
      <nameSlot></nameSlot>
      <collapseSlot></collapseSlot>
    </properties>
    <children role="supertypes">
      <node id="649cc715-56d8-4090-9401-9e697dbc9dec" concept="Structure.SuperType" name="HTTPFlow.Header">
        <properties>
          <conceptKey>HTTPFlow.Header</conceptKey>
        </properties>
      </node>
    </children>
    <children role="implements">
    </children>
    <children role="properties">
      <node id="a3113517-62e6-4313-b80f-a1f92869812f" concept="Structure.PropertyDecl" name="name">
        <properties>
          <name>name</name>
          <typeName>HTTPFlow.HeaderName</typeName>
          <defaultValue>Content-Type</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
      <node id="2ca4769d-6e95-493b-85c2-9f175d6479f9" concept="Structure.PropertyDecl" name="value">
        <properties>
          <name>value</name>
          <typeName>string</typeName>
          <defaultValue></defaultValue>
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
