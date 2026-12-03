<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="fb0833c2-6bf0-492a-99ca-938e79df0aae" name="HTTPFlow.VariableExport">
  <nodes>
  <node id="22ed1c61-5060-40ee-a090-aa5c7178a0fb" concept="Structure.Concept" name="HTTPFlow.VariableExport">
    <properties>
      <key>HTTPFlow.VariableExport</key>
      <isAbstract>false</isAbstract>
      <isInterface>false</isInterface>
      <isRoot>true</isRoot>
      <alias></alias>
      <isOfferedInCompletion>true</isOfferedInCompletion>
      <description>A named variable extracted from a response.</description>
      <nameSlot>name</nameSlot>
      <collapseSlot></collapseSlot>
    </properties>
    <children role="supertypes">
    </children>
    <children role="implements">
    </children>
    <children role="properties">
      <node id="1d637b04-48a4-415d-b85a-4efdd83622ad" concept="Structure.PropertyDecl" name="name">
        <properties>
          <name>name</name>
          <typeName>string</typeName>
          <defaultValue>token</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
      <node id="4bc73bad-3537-4db0-8c39-f04596f7adcb" concept="Structure.PropertyDecl" name="jsonPath">
        <properties>
          <name>jsonPath</name>
          <typeName>string</typeName>
          <defaultValue>$.access_token</defaultValue>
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
