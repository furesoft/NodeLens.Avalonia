<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="2265efa0-d2a2-4f47-a98b-2c039fb94f16" name="HTTPFlow.ApiCollection">
  <nodes>
  <node id="93794a82-2520-4b6d-a2c2-f7bfad37fe91" concept="Structure.Concept" name="HTTPFlow.ApiCollection">
    <properties>
      <key>HTTPFlow.ApiCollection</key>
      <isAbstract>false</isAbstract>
      <isInterface>false</isInterface>
      <isRoot>true</isRoot>
      <alias></alias>
      <isOfferedInCompletion>true</isOfferedInCompletion>
      <description>An ordered API request chain.</description>
      <nameSlot>name</nameSlot>
      <collapseSlot></collapseSlot>
    </properties>
    <children role="supertypes">
    </children>
    <children role="implements">
      <node id="2d496614-043f-4b12-8c00-4d2da23f4264" concept="Structure.SuperType" name="Framework.Named">
        <properties>
          <conceptKey>Framework.Named</conceptKey>
        </properties>
      </node>
    </children>
    <children role="properties">
      <node id="26c5ed83-7382-426e-b517-b4a990138a0a" concept="Structure.PropertyDecl" name="name">
        <properties>
          <name>name</name>
          <typeName>string</typeName>
          <defaultValue>API</defaultValue>
          <description></description>
          <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
        </properties>
      </node>
    </children>
    <children role="children">
      <node id="116c6d61-8a50-43b6-9d8e-f04b685b2b21" concept="Structure.ChildDecl" name="requests">
        <properties>
          <name>requests</name>
          <childConceptKey>HTTPFlow.Request</childConceptKey>
          <cardinality>0..n</cardinality>
        </properties>
      </node>
    </children>
    <children role="references">
    </children>
  </node>
  </nodes>
</model>
