<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="740ca2ee-aa57-427b-aef9-33392c437208" name="HTTPFlow.VariableHeader">
  <nodes>
    <node id="7479a207-c6f0-402d-87e6-2a6921d73824" concept="Structure.Concept" name="HTTPFlow.VariableHeader">
      <properties>
        <key>HTTPFlow.VariableHeader</key>
        <isAbstract>false</isAbstract>
        <isInterface>false</isInterface>
        <isRoot>true</isRoot>
        <alias></alias>
        <isOfferedInCompletion>true</isOfferedInCompletion>
        <description>A header whose value refers to a variable exported by an earlier request.</description>
        <nameSlot></nameSlot>
        <collapseSlot></collapseSlot>
      </properties>
      <children role="supertypes">
        <node id="bdc5311b-17d4-4fae-a012-76013a94d410" concept="Structure.SuperType" name="HTTPFlow.Header">
          <properties>
            <conceptKey>HTTPFlow.Header</conceptKey>
          </properties>
        </node>
      </children>
      <children role="properties">
        <node id="31108e1c-9a05-4d19-b5cc-264831c62178" concept="Structure.PropertyDecl" name="name">
          <properties>
            <name>name</name>
            <typeName>HTTPFlow.HeaderName</typeName>
            <defaultValue>Authorization</defaultValue>
            <description></description>
            <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
          </properties>
        </node>
        <node id="75a52e09-2fb3-4917-a5b7-02965df57dec" concept="Structure.PropertyDecl" name="prefix">
          <properties>
            <name>prefix</name>
            <typeName>string</typeName>
            <defaultValue>Bearer </defaultValue>
            <description></description>
            <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
          </properties>
        </node>
      </children>
      <children role="references">
        <node id="7ef8cad6-1739-4911-a60e-50fba841a203" concept="Structure.ReferenceDecl" name="variable">
          <properties>
            <name>variable</name>
            <targetConceptKey>HTTPFlow.VariableExport</targetConceptKey>
            <allowOwnSubtree>false</allowOwnSubtree>
          </properties>
        </node>
      </children>
    </node>
  </nodes>
</model>