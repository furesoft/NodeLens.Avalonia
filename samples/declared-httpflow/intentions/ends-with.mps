<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="763d4a89-69e9-48a7-9641-bb1971c825bb" name="add-ends-with-assertion">
  <nodes>
    <node id="316947b3-4997-48aa-a7b0-f405ea2870a5" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add ends with assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="ab94f943-14e8-476a-bd79-e0afd6da9286" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="69d67b55-725d-4a71-a70f-a99320cbea25" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Ends with</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
